$ErrorActionPreference = 'Stop'
$root = Resolve-Path "$PSScriptRoot/../.."
$version = ([xml](Get-Content -Raw "$root/source/Directory.Build.props")).SelectSingleNode('//Version').InnerText

# Keep repository props and previously restored packages out of both consumers.
$temp = [IO.Directory]::CreateTempSubdirectory()
try {
    $env:NUGET_PACKAGES = "$temp/packages"
    $feed = [Security.SecurityElement]::Escape("$root/artifacts/packages")
    @"
<configuration>
  <packageSources>
    <clear />
    <add key="packed" value="$feed" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="packed"><package pattern="TimeWarp.Muundo*" /></packageSource>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
"@ | Set-Content "$temp/nuget.config"

    foreach ($package in 'Conformance', 'DevTools') {
        Write-Host "Testing TimeWarp.Muundo.$package $version"
        $project = New-Item -ItemType Directory "$temp/$package"
        Copy-Item "$PSScriptRoot/$($package.ToLowerInvariant()).cs.in" "$project/Program.cs"
        @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="TimeWarp.Muundo.$package" Version="[$version]" />
  </ItemGroup>
</Project>
"@ | Set-Content "$project/consumer.csproj"

        Push-Location $project
        try {
            dotnet restore --configfile "$temp/nuget.config"
            if ($LASTEXITCODE) { exit $LASTEXITCODE }
            dotnet run --no-restore
            if ($LASTEXITCODE) { exit $LASTEXITCODE }
        } finally {
            Pop-Location
        }
    }
} finally {
    Remove-Item -Recurse -Force $temp
}
