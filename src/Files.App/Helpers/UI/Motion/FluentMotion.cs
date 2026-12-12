// Copyright (c) Files Community
// Licensed under the MIT License.

using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Hosting;
using System.Numerics;
using Windows.UI.ViewManagement;

namespace Files.App.Helpers.UI.Motion
{
	internal static class FluentMotion
	{
		public const int TabSwitchDurationMilliseconds = 120;
		public const int DirectoryItemRevealDurationMilliseconds = 100;
		public const int DirectoryItemRevealMaxCount = 60;
		public const int SpecialPageTransitionDurationMilliseconds = 167;
		public const float DirectoryItemRevealStartOpacity = 0.75f;
		public const float SpecialPageTransitionOffset = 6f;

		private static readonly UISettings SystemUISettings = new();

		private const float StartOpacity = 0.65f;

		public static bool IsEnabled
			=> Ioc.Default.GetRequiredService<IAppearanceSettingsService>().ExperimentalMotion && SystemUISettings.AnimationsEnabled;

		public static void FadeContent(UIElement element, int durationMilliseconds, float startOpacity = StartOpacity, float horizontalOffset = 0f)
		{
			if (!IsEnabled || element is not FrameworkElement { IsLoaded: true })
				return;

			var visual = ElementCompositionPreview.GetElementVisual(element);
			var compositor = visual.Compositor;
			var easing = compositor.CreateCubicBezierEasingFunction(new Vector2(0f, 0f), new Vector2(0f, 1f));

			var opacityAnimation = compositor.CreateScalarKeyFrameAnimation();
			opacityAnimation.Duration = TimeSpan.FromMilliseconds(durationMilliseconds);
			opacityAnimation.InsertKeyFrame(0f, startOpacity);
			opacityAnimation.InsertKeyFrame(1f, 1f, easing);

			visual.Opacity = 1f;
			visual.StartAnimation("Opacity", opacityAnimation);

			if (horizontalOffset == 0f)
				return;

			var offsetAnimation = compositor.CreateVector3KeyFrameAnimation();
			offsetAnimation.Duration = TimeSpan.FromMilliseconds(durationMilliseconds);
			offsetAnimation.InsertKeyFrame(0f, new Vector3(horizontalOffset, 0f, 0f));
			offsetAnimation.InsertKeyFrame(1f, Vector3.Zero, easing);
			visual.Offset = Vector3.Zero;
			visual.StartAnimation(nameof(visual.Offset), offsetAnimation);
		}

		public static void Cancel(UIElement element)
		{
			var visual = ElementCompositionPreview.GetElementVisual(element);
			visual.StopAnimation("Opacity");
			visual.StopAnimation(nameof(visual.Offset));
			visual.Opacity = 1f;
			visual.Offset = Vector3.Zero;
		}
	}
}
