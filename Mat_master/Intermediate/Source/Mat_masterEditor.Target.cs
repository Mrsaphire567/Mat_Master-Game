using UnrealBuildTool;

public class Mat_masterEditorTarget : TargetRules
{
	public Mat_masterEditorTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Editor;
		ExtraModuleNames.Add("Mat_master");
	}
}
