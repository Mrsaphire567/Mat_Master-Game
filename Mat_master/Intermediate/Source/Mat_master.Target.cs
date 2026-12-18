using UnrealBuildTool;

public class Mat_masterTarget : TargetRules
{
	public Mat_masterTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Game;
		ExtraModuleNames.Add("Mat_master");
	}
}
