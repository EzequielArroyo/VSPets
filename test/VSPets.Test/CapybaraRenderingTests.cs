using System;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows.Media.Imaging;
using VSPets.Animation;
using VSPets.Models;

namespace VSPets.Test;

[TestClass]
public class CapybaraRenderingTests
{
    [TestMethod]
    [DataRow(PetColor.Brown)]
    [DataRow(PetColor.LightBrown)]
    [DataRow(PetColor.Gray)]
    [DataRow(PetColor.White)]
    public void RenderFrame_AllStatesHaveVisibleFrozenFramesAndMovingLegs(PetColor color)
    {
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                foreach (PetSize size in Enum.GetValues(typeof(PetSize)))
                {
                    foreach (PetState state in Enum.GetValues(typeof(PetState)))
                    {
                        CheckFrames(color, (int)size, state);
                    }
                }
            }
            catch (Exception ex)
            {
                failure = ExceptionDispatchInfo.Capture(ex);
            }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.IsTrue(thread.Join(TimeSpan.FromSeconds(30)), "WPF rendering timed out.");
        failure?.Throw();
    }

    private static void CheckFrames(PetColor color, int size, PetState state)
    {
        var renderer = ProceduralSpriteRenderer.Instance;
        int count = renderer.GetFrameCount(state);
        Assert.IsGreaterThan(0, count);
        int[][] frames = new int[count][];
        for (int frame = 0; frame < count; frame++)
        {
            string context = $"{color}, {size}px, {state}, frame {frame}";
            BitmapSource sprite = renderer.RenderFrame(PetType.Capybara, color, state, frame, size);
            Assert.IsNotNull(sprite, context);
            Assert.IsTrue(sprite.IsFrozen, context);
            Assert.AreEqual(size, sprite.PixelWidth, context);
            Assert.AreEqual(size, sprite.PixelHeight, context);
            frames[frame] = new int[size * size];
            sprite.CopyPixels(frames[frame], size * sizeof(int), 0);
            Assert.IsTrue(frames[frame].Any(pixel => (pixel >>> 24) != 0), context);
        }

        if (state is PetState.Walking or PetState.Running or PetState.Entering
            or PetState.Exiting or PetState.Chasing)
        {
            // Opposite strides share the same body height. A bobbing generic sprite is insufficient.
            Assert.AreEqual(4, count);
            Assert.IsFalse(frames[1].SequenceEqual(frames[3]), $"{color}, {size}px, {state}: identical strides");
        }
    }
}
