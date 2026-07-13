param(
    [string]$SourcePath = (Join-Path $PSScriptRoot '..\..\..\source (OG)\TerraInvicta_Data\StreamingAssets\Templates\TILaserWeaponTemplate.json'),
    [string]$OutputPath = (Join-Path $PSScriptRoot '..\Manual JSON\TILaserWeaponTemplate.json'),
    [double]$TargetSpotDiameter_m = 1.0,
    [double]$AiryDiameterCoefficient = 2.44,
    [double]$LaserJitterMultiplier = 1.0,
    [double]$MaximumOperationalRange_km = 0.0
)

$ErrorActionPreference = 'Stop'

if ([double]::IsNaN($TargetSpotDiameter_m) -or
    [double]::IsInfinity($TargetSpotDiameter_m) -or
    $TargetSpotDiameter_m -le 0) {
    throw 'TargetSpotDiameter_m must be a finite value greater than zero.'
}
if ([double]::IsNaN($AiryDiameterCoefficient) -or
    [double]::IsInfinity($AiryDiameterCoefficient) -or
    $AiryDiameterCoefficient -le 0) {
    throw 'AiryDiameterCoefficient must be a finite value greater than zero.'
}
if ([double]::IsNaN($LaserJitterMultiplier) -or
    [double]::IsInfinity($LaserJitterMultiplier) -or
    $LaserJitterMultiplier -lt 0) {
    throw 'LaserJitterMultiplier must be a finite value greater than or equal to zero.'
}
if ([double]::IsNaN($MaximumOperationalRange_km) -or
    [double]::IsInfinity($MaximumOperationalRange_km) -or
    $MaximumOperationalRange_km -lt 0) {
    throw 'MaximumOperationalRange_km must be a finite value greater than or equal to zero.'
}

if (-not (Test-Path -LiteralPath $SourcePath)) {
    throw "Source laser template was not found: $SourcePath"
}

$outputDirectory = Split-Path -Parent $OutputPath
if (-not (Test-Path -LiteralPath $outputDirectory)) {
    New-Item -ItemType Directory -Path $outputDirectory | Out-Null
}

$number = '[-+]?(?:\d+(?:\.\d*)?|\.\d+)(?:[eE][-+]?\d+)?'
$name = $null
$radiusCm = $null
$wavelengthNm = $null
$beamQuality = 1.3
$jitterRad = 2.5e-7
$changed = 0
$invalid = 0
$capped = 0
$lines = Get-Content -LiteralPath $SourcePath

for ($index = 0; $index -lt $lines.Count; $index++) {
    $line = $lines[$index]

    if ($line -match '"dataName"\s*:\s*"([^"]+)"') {
        $name = $Matches[1]
        $radiusCm = $null
        $wavelengthNm = $null
        $beamQuality = 1.3
        $jitterRad = 2.5e-7
    }
    elseif ($line -match ('"mirrorRadius_cm"\s*:\s*(' + $number + ')')) {
        $radiusCm = [double]::Parse($Matches[1], [Globalization.CultureInfo]::InvariantCulture)
    }
    elseif ($line -match ('"wavelength_nm"\s*:\s*(' + $number + ')')) {
        $wavelengthNm = [double]::Parse($Matches[1], [Globalization.CultureInfo]::InvariantCulture)
    }
    elseif ($line -match ('"beam_quality"\s*:\s*(' + $number + ')')) {
        $beamQuality = [double]::Parse($Matches[1], [Globalization.CultureInfo]::InvariantCulture)
    }
    elseif ($line -match ('"jitter_Rad"\s*:\s*(' + $number + ')')) {
        $jitterRad = [double]::Parse($Matches[1], [Globalization.CultureInfo]::InvariantCulture)
    }
    elseif ($line -match '"targetingRange_km"\s*:') {
        if ($null -eq $radiusCm -or $null -eq $wavelengthNm -or $radiusCm -le 0 -or $wavelengthNm -le 0) {
            Write-Warning "Keeping fallback range for $name because its optics are invalid."
            $invalid++
            continue
        }

        $diameterM = 2.0 * $radiusCm / 100.0
        $wavelengthM = $wavelengthNm / 1e9
        # Match the runtime template schema: beam quality and jitter are Singles.
        # Wavelength remains double here so the raw 0.1 nm fallback is preserved.
        $quality = [Math]::Max(1.0, [double][single]$beamQuality)
        $jitter = [Math]::Max(
            0.0,
            [double][single]$jitterRad * $LaserJitterMultiplier)
        $diffractionDiameter = $AiryDiameterCoefficient * $quality * $wavelengthM / $diameterM
        $jitterDiameter = 2.0 * $jitter
        $theta = [Math]::Sqrt($diffractionDiameter * $diffractionDiameter + $jitterDiameter * $jitterDiameter)
        $rangeKm = $TargetSpotDiameter_m / (1000.0 * $theta)
        if ($MaximumOperationalRange_km -gt 0 -and $rangeKm -gt $MaximumOperationalRange_km) {
            $rangeKm = $MaximumOperationalRange_km
            $capped++
        }

        # Store whole kilometres as requested. Floor rather than round-to-nearest so
        # serialization can never extend a weapon beyond the physical spot-size limit.
        $rangeInteger = [Math]::Floor($rangeKm)
        if ($rangeInteger -lt 0) {
            $rangeInteger = 0
        }
        # targetingRange_km is a Single. Above 2^24 km not every integer is exactly
        # representable, so move one float ULP downward if the cast rounded upward.
        [single]$rangeFloat = $rangeInteger
        if ([double]$rangeFloat -gt $rangeInteger) {
            $bits = [BitConverter]::ToInt32([BitConverter]::GetBytes($rangeFloat), 0) - 1
            $rangeFloat = [BitConverter]::ToSingle([BitConverter]::GetBytes($bits), 0)
        }
        $serializedRange = ([double]$rangeFloat).ToString('0', [Globalization.CultureInfo]::InvariantCulture)
        $lines[$index] = $line -replace '("targetingRange_km"\s*:\s*)[-+0-9.eE]+', ('${1}' + $serializedRange)
        $changed++
    }
}

[IO.File]::WriteAllLines($OutputPath, $lines, [Text.UTF8Encoding]::new($false))
Write-Host "Generated $OutputPath ($changed ranges, $capped capped, $invalid fallback)."
