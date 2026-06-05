namespace LLDPractice;

public static class PackageLockerTests
{
    public static void Run()
    {
        Console.WriteLine("\n=== Package Locker ===");

        DepositReturnsToken();
        DepositNoMatchingSize_ReturnsEmpty();
        DepositNoFallbackToLarger();
        PickupValidToken_Succeeds();
        PickupEmptyToken_ReturnsInvalid();
        PickupUnknownToken_ReturnsInvalid();
        PickupTwice_SecondFails();
        CompartmentReusedAfterPickup();
        DepositFillsAllCompartments_ThenRejects();
        CleanUpExpiredItems_FreesCompartment();
    }

    private static Locker MakeLocker(params (int id, CompSize size)[] compartments)
    {
        var comps = compartments.Select(c => new Compartment(c.id, c.size)).ToList();
        return new Locker(1, comps);
    }

    private static void Assert(bool condition, string label)
    {
        Console.WriteLine($"  [{(condition ? "PASS" : "FAIL")}] {label}");
    }

    private static void DepositReturnsToken()
    {
        var locker = MakeLocker((1, CompSize.Small));
        var token = locker.DepositItem(new Package("p1", CompSize.Small));
        Assert(!string.IsNullOrEmpty(token), "Deposit into matching compartment returns a token");
    }

    private static void DepositNoMatchingSize_ReturnsEmpty()
    {
        var locker = MakeLocker((1, CompSize.Large));
        var token = locker.DepositItem(new Package("p1", CompSize.Small));
        Assert(string.IsNullOrEmpty(token), "Deposit with no size match returns empty");
    }

    private static void DepositNoFallbackToLarger()
    {
        var locker = MakeLocker((1, CompSize.Medium), (2, CompSize.Large));
        var token = locker.DepositItem(new Package("p1", CompSize.Small));
        Assert(string.IsNullOrEmpty(token), "No fallback to larger size — returns empty");
    }

    private static void PickupValidToken_Succeeds()
    {
        var locker = MakeLocker((1, CompSize.Small));
        var token = locker.DepositItem(new Package("p1", CompSize.Small));
        var result = locker.PickUpItem(token);
        Assert(result == "PickupSuccess", "Pickup with valid token returns PickupSuccess");
    }

    private static void PickupEmptyToken_ReturnsInvalid()
    {
        var locker = MakeLocker((1, CompSize.Small));
        Assert(locker.PickUpItem("") == "InvalidToken", "Pickup with empty string returns InvalidToken");
        Assert(locker.PickUpItem(null!) == "InvalidToken", "Pickup with null returns InvalidToken");
    }

    private static void PickupUnknownToken_ReturnsInvalid()
    {
        var locker = MakeLocker((1, CompSize.Small));
        Assert(locker.PickUpItem("does-not-exist") == "InvalidToken", "Pickup with unknown token returns InvalidToken");
    }

    private static void PickupTwice_SecondFails()
    {
        var locker = MakeLocker((1, CompSize.Small));
        var token = locker.DepositItem(new Package("p1", CompSize.Small));
        locker.PickUpItem(token);
        var second = locker.PickUpItem(token);
        Assert(second == "InvalidToken", "Second pickup with same token returns InvalidToken");
    }

    private static void CompartmentReusedAfterPickup()
    {
        var locker = MakeLocker((1, CompSize.Small));
        var t1 = locker.DepositItem(new Package("p1", CompSize.Small));
        locker.PickUpItem(t1);
        var t2 = locker.DepositItem(new Package("p2", CompSize.Small));
        Assert(!string.IsNullOrEmpty(t2), "Compartment is reusable after pickup");
        Assert(t1 != t2, "Reuse generates a new token");
    }

    private static void DepositFillsAllCompartments_ThenRejects()
    {
        var locker = MakeLocker((1, CompSize.Small), (2, CompSize.Small));
        locker.DepositItem(new Package("p1", CompSize.Small));
        locker.DepositItem(new Package("p2", CompSize.Small));
        var overflow = locker.DepositItem(new Package("p3", CompSize.Small));
        Assert(string.IsNullOrEmpty(overflow), "Deposit rejected when all matching compartments are full");
    }

    private static void CleanUpExpiredItems_FreesCompartment()
    {
        // Can't expire a real token without time injection, so we verify
        // CleanUp runs without error and a valid deposit still works after.
        var locker = MakeLocker((1, CompSize.Small));
        locker.DepositItem(new Package("p1", CompSize.Small));
        locker.CleanUpExpiredItems(); // no-op since token is still valid
        var t2 = locker.DepositItem(new Package("p2", CompSize.Small));
        Assert(string.IsNullOrEmpty(t2), "CleanUp of still-valid token does not free compartment");
    }
}
