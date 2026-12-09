using Barotrauma;
using Barotrauma.Plugins;
using HomeAndHarbor;
using Microsoft.Xna.Framework;

namespace BetterSingularityReactorAutomaticControl;

/*
internal sealed class AutoTempState
{
    //internal double NextContainmentErrorLogTime = 0.0;//for test

}
*/
internal static class AutoTempReplacement
{
    private const string StateKey = "BetterSingularityReactorAutomaticControl.AutoTempState";

    /// <summary>
    /// Returns state attached to this specific reactor instance.
    /// Barotrauma stores ExtraFields in a ConditionalWeakTable keyed by the reactor,
    /// so the state is collectible together with the reactor. The table is also
    /// cleared explicitly when the plugin unloads.
    /// </summary>
    /*
    internal static AutoTempState GetState(SingularityReactor reactor)
    {
        AutoTempState? state = reactor.GetExtraField<AutoTempState>(StateKey);
        if (state != null)
        {
            return state;
        }

        state = new AutoTempState();
        reactor.SetExtraField(StateKey, state);
        return state;
    }
    */

    /// <summary>
    /// Paste the body of your replacement UpdateAutoTemp method here.
    /// Keep this static signature so the Harmony prefix can call it.
    /// Use <c>reactor.MemberName</c> for instance fields, properties, and methods.
    /// </summary>
    internal static void UpdateAutoTemp(
        SingularityReactor reactor,
        float speed,
        float deltaTime,
        Character? operatingCharacter)
    {
        /* //for test
        AutoTempState state = GetState(reactor);
        if (Timing.TotalTime >= state.NextContainmentErrorLogTime)
        {
            Plugin.DebugConsole.NewMessage(
                $"Item {reactor.Item.ID}: containmentFieldMatchError = {reactor.containmentFieldMatchError:F4}");
            state.NextContainmentErrorLogTime = Timing.TotalTime + 1.0;
        }
        */

        float generatedPower = reactor.GetGeneratedPower();
        float maxOutput = reactor.GetMaxOutput();
        float load = MathHelper.Clamp(reactor.Load,0,maxOutput);

        //almost at the instability threshold, reduce feeding rate and increase containment
        bool closeToEscapeThreshold = 
            reactor.currentInstability > reactor.SingularityEscapeMinInstability / 100.0f  - 0.05f ||
            reactor.escapeContainmentTimer > reactor.EscapeContainmentDelay / 2.0f;
        if (closeToEscapeThreshold)
        {
            reactor.TargetFeedingRate -= speed * 10 * deltaTime;
            reactor.TargetContainmentRate += speed * 10 * deltaTime;
        }
        else 
        {
            if (Math.Abs(load - generatedPower) > 1.0f)
            {
                if (reactor.Singularity == null)
                {
                    //no singularity yet -> no point in cranking the feeding rate up in hopes of more power
                    //that'll just lead to overloading the grid when the singularity appears
                    reactor.TargetFeedingRate = 5.0f;
                }
                else
                {
                    const float Kp = 5.0f;//empirical parameters
                    float desiredFeedingRate = 50.0f * (load + Kp * (load - generatedPower)) / maxOutput;
                    desiredFeedingRate = adjustValueWithoutOverShooting(reactor.TargetFeedingRate, desiredFeedingRate, speed * 5 * deltaTime);
                    reactor.TargetFeedingRate = MathHelper.Clamp(desiredFeedingRate,reactor.FeedingRate - 5,reactor.FeedingRate + 5);
                }
            }
            reactor.TargetContainmentRate = adjustValueWithoutOverShooting(reactor.TargetContainmentRate, 0.0f, speed * 5 * deltaTime);
        }



        const float ElectricalSkill100ContainmentFieldMatchError=0.1375f;


        //higher level characters can also adjust the containment field
        //"fake" how well the bots are playing the containment field minigame: the higher their skill, the smaller the error.
        reactor.containmentFieldMatchError = ElectricalSkill100ContainmentFieldMatchError;
        float targetAmplitude = reactor.containmentFieldTargetAmplitude;
        float targetOffset = reactor.containmentFieldTargetOffset;
#if CLIENT
        //match the target values at the center of the graph (where they're compared against), not the latest ones at the right edge
        (targetAmplitude, targetOffset) = reactor.GetContainmentFieldTargetAtGraphCenter();
#endif
        reactor.containmentFieldAmplitude = targetAmplitude;
        reactor.containmentFieldOffset = targetOffset;
#if CLIENT
        if (reactor.ContainmentFieldAmplitudeScrollBar != null)
        {
            reactor.ContainmentFieldAmplitudeScrollBar.BarScrollValue = reactor.containmentFieldAmplitude;
            reactor.ContainmentFieldOffsetScrollBar.BarScrollValue = -reactor.containmentFieldOffset;
        }
        reactor.FeedingRateScrollBar.BarScroll = reactor.TargetFeedingRate / 100.0f;
        reactor.ContainmentRateScrollBar.BarScroll = reactor.TargetContainmentRate / 100.0f;
#endif

        static float adjustValueWithoutOverShooting(float current, float target, float speed)
        {
            return target < current ? Math.Max(target, current - speed) : Math.Min(target, current + speed);
        }
    }
}
