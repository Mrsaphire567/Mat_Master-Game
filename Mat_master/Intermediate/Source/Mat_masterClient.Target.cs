using UnrealBuildTool;

public class Mat_masterClientTarget : TargetRules
{
	public Mat_masterClientTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Client;
		ExtraModuleNames.Add("Mat_master");
	}
}
