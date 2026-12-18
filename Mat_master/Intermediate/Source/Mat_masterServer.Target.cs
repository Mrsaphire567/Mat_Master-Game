using UnrealBuildTool;

public class Mat_masterServerTarget : TargetRules
{
	public Mat_masterServerTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Server;
		ExtraModuleNames.Add("Mat_master");
	}
}
