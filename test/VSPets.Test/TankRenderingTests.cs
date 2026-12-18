using System;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows.Media.Imaging;
using VSPets.Animation;
using VSPets.Models;

namespace VSPets.Test;

[TestClass]
public class TankRenderingTests
{
    // Any value outside the catalog falls back to the generic sprite.
    private const PetType GenericType = (PetType)999;

    // CA-008
    [TestMethod]
    [DataRow(PetColor.Green)]
    [DataRow(PetColor.Gray)]
    [DataRow(PetColor.DarkGray)]
    [DataRow(PetColor.Brown)]
    public void RenderFrame_AllStatesHaveVisibleFrozenOwnFramesAndMovingTracks(PetColor color)
    {
        RunOnSta(() =>
        {
            foreach (PetSize size in Enum.GetValues(typeof(PetSize)))
            {
                foreach (PetState state in Enum.GetValues(typeof(PetState)))
                {
                    CheckFrames(color, (int)size, state);
                }
            }
        });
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
            BitmapSource sprite = renderer.RenderFrame(PetType.Tank, color, state, frame, size);
            Assert.IsNotNull(sprite, context);
            Assert.IsTrue(sprite.IsFrozen, context);
            Assert.AreEqual(size, sprite.PixelWidth, context);
            Assert.AreEqual(size, sprite.PixelHeight, context);
            frames[frame] = Pixels(sprite);
            Assert.IsTrue(frames[frame].Any(pixel => (pixel >>> 24) != 0), context);

            int[] generic = Pixels(renderer.RenderFrame(GenericType, color, state, frame, size));
            Assert.IsFalse(frames[frame].SequenceEqual(generic), $"{context}: generic sprite");
        }

        if (state is PetState.Walking or PetState.Running or PetState.Entering
            or PetState.Exiting or PetState.Chasing)
        {
            Assert.AreEqual(4, count);
            Assert.IsFalse(frames[0].SequenceEqual(frames[1]), $"{color}, {size}px, {state}: static tracks");
            Assert.IsFalse(frames[1].SequenceEqual(frames[3]), $"{color}, {size}px, {state}: identical strides");
        }
    }

    private static int[] Pixels(BitmapSource sprite)
    {
        int[] pixels = new int[sprite.PixelWidth * sprite.PixelHeight];
        sprite.CopyPixels(pixels, sprite.PixelWidth * sizeof(int), 0);
        return pixels;
    }

    private static void RunOnSta(Action action)
    {
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                failure = ExceptionDispatchInfo.Capture(ex);
            }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.IsTrue(thread.Join(TimeSpan.FromSeconds(60)), "WPF rendering timed out.");
        failure?.Throw();
    }
}
