using static Runner;

Test("speedx: no auto proceed on merchant screens, unchanged elsewhere", () =>
{
    var p = new Player(1, Path.Combine(Work, "speedx"));
    Eq(p.Call<bool>("AutoProceeds", "NBlitzMerchantRoom"), true, "without the patch the merchant is left");
    p.Call("StartSpeedX");
    Eq(p.Call<bool>("AutoProceeds", "NBlitzMerchantRoom"), false, "blitz merchant");
    Eq(p.Call<bool>("AutoProceeds", "NMerchantRoom"), false, "normal merchant");
    Eq(p.Call<bool>("AutoProceeds", "NRewardsScreen"), true, "rewards screen");
});

// ---------------- the installed game and MODs ----------------
foreach (var (name, check) in CompatTests.Checks()) Test(name, check);

return Done();
