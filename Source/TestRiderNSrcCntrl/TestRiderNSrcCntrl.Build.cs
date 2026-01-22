// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class TestRiderNSrcCntrl : ModuleRules
{
	public TestRiderNSrcCntrl(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"TestRiderNSrcCntrl",
			"TestRiderNSrcCntrl/Variant_Platforming",
			"TestRiderNSrcCntrl/Variant_Platforming/Animation",
			"TestRiderNSrcCntrl/Variant_Combat",
			"TestRiderNSrcCntrl/Variant_Combat/AI",
			"TestRiderNSrcCntrl/Variant_Combat/Animation",
			"TestRiderNSrcCntrl/Variant_Combat/Gameplay",
			"TestRiderNSrcCntrl/Variant_Combat/Interfaces",
			"TestRiderNSrcCntrl/Variant_Combat/UI",
			"TestRiderNSrcCntrl/Variant_SideScrolling",
			"TestRiderNSrcCntrl/Variant_SideScrolling/AI",
			"TestRiderNSrcCntrl/Variant_SideScrolling/Gameplay",
			"TestRiderNSrcCntrl/Variant_SideScrolling/Interfaces",
			"TestRiderNSrcCntrl/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
