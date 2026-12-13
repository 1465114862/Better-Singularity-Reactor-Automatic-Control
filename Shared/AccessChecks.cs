using System.Runtime.CompilerServices;

[assembly: IgnoresAccessChecksTo("BarotraumaCore")]
[assembly: IgnoresAccessChecksTo("Barotrauma")]
[assembly: IgnoresAccessChecksTo("DedicatedServer")]
#if CLIENT
[assembly: IgnoresAccessChecksTo("HomeAndHarborClient")]
#else
[assembly: IgnoresAccessChecksTo("HomeAndHarborServer")]
#endif
