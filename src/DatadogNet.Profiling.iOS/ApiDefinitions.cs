using Foundation;
using ObjCRuntime;

namespace DatadogProfiling
{
	[BaseType (typeof(NSObject))]
	[DisableDefaultCtor]
	interface DDProfiling
	{
		[Static, Export ("enableWith:")]
		void EnableWith (DDProfilingConfiguration configuration);

		[Static, Export ("enableWith:instanceName:")]
		void EnableWith (DDProfilingConfiguration configuration, [NullAllowed] string instanceName);
	}

	[BaseType (typeof(NSObject))]
	interface DDProfilingConfiguration
	{
		[Export ("initWithCustomEndpoint:applicationLaunchSampleRate:continuousSampleRate:")]
		NativeHandle Constructor ([NullAllowed] NSUrl customEndpoint, float applicationLaunchSampleRate, float continuousSampleRate);

		[NullAllowed, Export ("customEndpoint", ArgumentSemantic.Copy)]
		NSUrl CustomEndpoint { get; set; }

		[Export ("applicationLaunchSampleRate")]
		float ApplicationLaunchSampleRate { get; set; }

		[Export ("continuousSampleRate")]
		float ContinuousSampleRate { get; set; }
	}
}
