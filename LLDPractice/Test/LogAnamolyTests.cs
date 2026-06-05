namespace LLDPractice;

public static class LogAnamolyTests
{
    public static void Run()
    {
        Console.WriteLine("\n=== Log Anomalies ===");

        Example1_MultipleAnomalyTypes();
        Example2_CleanOpenClose_NoAnomalies();
        Example3_OpenedTwice();
        Example4_CloseWithoutOpen_And_InterveningAction();
        Example5_ClosedBeforeOpen_DifferentAgent_InterveningAction();
        EmptyLog_NoAnomalies();
        TicketNeverClosed_IsAnomaly();
        AgentClosesTicket_AfterInterveningOpen_IsAnomaly();
        MultipleIndependentAgents_AllClean();
        SameAgent_SequentialCleanTickets_NoAnomalies();
        AgentOpensChainOfThree_FirstTwoAreAnomalies();
        CloseSameTicketTwice_SecondCloseIsAnomaly();
        ReopenAfterClean_Close_IsAnomaly();
        InterleavedCleanTickets_DifferentAgents_NoAnomalies();
        WrongAgentClose_ThenRightAgentClose_StillAnomaly();
        AllClosesNoOpens_AllAnomalies();
        InterveningCloseOnNonExistentTicket_DualAnomaly();
        ChainOfInterveningCloses_AllAnomaly();
        ClosedBeforeOpen_ThenDifferentAgentOpens_IsAnomaly();
        MixedAgents_OneAnomalyRestClean();
        LargeCleanLog_NoAnomalies();
        TwoAgentsOpenSameTicket_IsAnomaly();
    }

    private static void Assert(bool condition, string label)
    {
        Console.WriteLine($"  [{(condition ? "PASS" : "FAIL")}] {label}");
    }

    private static void AssertAnomalies(List<int> actual, List<int> expected, string label)
    {
        var sortedActual = actual.OrderBy(x => x).ToList();
        var sortedExpected = expected.OrderBy(x => x).ToList();
        Assert(sortedActual.SequenceEqual(sortedExpected), label);
    }

    private static Tuple<string, string, int> Entry(string agent, string action, int ticket) =>
        Tuple.Create(agent, action, ticket);

    // Example 1: 2 closed before open, 32 opened multiple times, 7 different agents,
    //            8 agent did action in between, 36 never closed
    private static void Example1_MultipleAnomalyTypes()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Dwight", "close", 2),
            Entry("Dwight", "open", 2),
            Entry("Drew", "open", 32),
            Entry("Drew", "close", 32),
            Entry("Drew", "open", 32),
            Entry("Drew", "close", 32),
            Entry("Susa", "open", 7),
            Entry("Jo", "close", 7),
            Entry("Susa", "open", 33),
            Entry("Jo", "open", 8),
            Entry("Jo", "open", 36),
            Entry("Jo", "close", 8),
            Entry("Susa", "close", 33)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 2, 32, 7, 8, 36 },
            "Example 1: closed-before-open, multi-open, wrong agent, intervening action, never closed");
    }

    // Example 2: single clean open/close by same agent → no anomalies
    private static void Example2_CleanOpenClose_NoAnomalies()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Alice", "close", 1)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int>(), "Example 2: clean open/close returns no anomalies");
    }

    // Example 3: ticket opened twice → anomaly
    private static void Example3_OpenedTwice()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Alice", "open", 1)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 1 }, "Example 3: ticket opened twice is anomaly");
    }

    // Example 4: close without open + agent does another action before closing their open ticket
    private static void Example4_CloseWithoutOpen_And_InterveningAction()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Drew", "open", 32),
            Entry("Drew", "close", 2),
            Entry("Drew", "close", 32)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 2, 32 },
            "Example 4: close without open and intervening action are both anomalies");
    }

    // Example 5: closed before opened + opened by different agent + intervening action
    private static void Example5_ClosedBeforeOpen_DifferentAgent_InterveningAction()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Dwight", "close", 2),
            Entry("Dwight", "open", 2),
            Entry("Drew", "open", 32),
            Entry("Drew", "open", 2),
            Entry("Drew", "close", 32)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 2, 32 },
            "Example 5: closed-before-open and intervening action are both anomalies");
    }

    private static void EmptyLog_NoAnomalies()
    {
        var log = new List<Tuple<string, string, int>>();
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int>(), "Empty log returns no anomalies");
    }

    private static void TicketNeverClosed_IsAnomaly()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 5)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 5 }, "Ticket opened but never closed is anomaly");
    }

    private static void AgentClosesTicket_AfterInterveningOpen_IsAnomaly()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Bob", "open", 10),
            Entry("Bob", "open", 11),
            Entry("Bob", "close", 11),
            Entry("Bob", "close", 10)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 10 },
            "Agent opens second ticket before closing first — first ticket is anomaly");
    }

    // --- Stress tests ---

    // Multiple agents each handling their own ticket with no interleaving → no anomalies
    private static void MultipleIndependentAgents_AllClean()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Bob", "open", 2),
            Entry("Charlie", "open", 3),
            Entry("Alice", "close", 1),
            Entry("Bob", "close", 2),
            Entry("Charlie", "close", 3)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int>(),
            "Stress: multiple independent agents, all clean → no anomalies");
    }

    // Same agent handles multiple tickets sequentially (clean each time) → no anomalies
    private static void SameAgent_SequentialCleanTickets_NoAnomalies()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Alice", "close", 1),
            Entry("Alice", "open", 2),
            Entry("Alice", "close", 2),
            Entry("Alice", "open", 3),
            Entry("Alice", "close", 3)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int>(),
            "Stress: same agent handles tickets sequentially → no anomalies");
    }

    // Agent opens 3 tickets in a row — each new open flags the previous one, last one abandoned
    private static void AgentOpensChainOfThree_FirstTwoAreAnomalies()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Alice", "open", 2),  // flags 1
            Entry("Alice", "open", 3),  // flags 2
            Entry("Alice", "close", 3)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 1, 2 },
            "Stress: agent opens chain of 3, closes last — first two are anomalies");
    }

    // Ticket properly closed then closed again — second close hits processedTickets
    private static void CloseSameTicketTwice_SecondCloseIsAnomaly()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Alice", "close", 1),
            Entry("Alice", "close", 1)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 1 },
            "Stress: ticket closed twice — second close is anomaly");
    }

    // Ticket properly closed then re-opened — re-open hits processedTickets
    private static void ReopenAfterClean_Close_IsAnomaly()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Alice", "close", 1),
            Entry("Alice", "open", 1)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 1 },
            "Stress: re-opening a cleanly closed ticket is anomaly");
    }

    // Tickets interleaved between two agents, each agent's ticket is clean
    private static void InterleavedCleanTickets_DifferentAgents_NoAnomalies()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Bob", "open", 2),
            Entry("Alice", "close", 1),
            Entry("Bob", "close", 2)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int>(),
            "Stress: interleaved clean tickets by different agents → no anomalies");
    }

    // Wrong agent closes ticket, then original agent closes it — ticket is anomaly
    private static void WrongAgentClose_ThenRightAgentClose_StillAnomaly()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Bob", "close", 1),    // wrong agent
            Entry("Alice", "close", 1)   // right agent, but anomaly already recorded
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 1 },
            "Stress: wrong-agent close followed by right-agent close — still anomaly");
    }

    // Only close actions, no opens at all
    private static void AllClosesNoOpens_AllAnomalies()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "close", 1),
            Entry("Bob", "close", 2),
            Entry("Charlie", "close", 3)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 1, 2, 3 },
            "Stress: all closes with no opens — all are anomalies");
    }

    // Agent intervenes by closing a ticket that was never opened — flags both the intervening target and their held ticket
    private static void InterveningCloseOnNonExistentTicket_DualAnomaly()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Alice", "close", 999)  // 999 never opened; also flags 1 as intervening anomaly
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 1, 999 },
            "Stress: intervening close on non-existent ticket flags both tickets");
    }

    // Chain of intervening closes on non-open tickets — all become anomalies
    private static void ChainOfInterveningCloses_AllAnomaly()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Alice", "close", 3),   // 1 → anomaly (intervening), 3 → anomaly (no open)
            Entry("Alice", "close", 4)    // 4 → anomaly (no open); Alice no longer tracked
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 1, 3, 4 },
            "Stress: chain of intervening closes — all flagged as anomalies");
    }

    // Ticket closed before open, then a different agent opens it — both flags apply
    private static void ClosedBeforeOpen_ThenDifferentAgentOpens_IsAnomaly()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "close", 5),   // anomaly: close without open
            Entry("Bob", "open", 5),
            Entry("Bob", "close", 5)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 5 },
            "Stress: closed before open, then different agent opens and closes cleanly — ticket is anomaly");
    }

    // Several agents clean, one agent has an anomaly — only that agent's ticket flagged
    private static void MixedAgents_OneAnomalyRestClean()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("Alice", "open", 1),
            Entry("Bob", "open", 2),
            Entry("Charlie", "open", 3),
            Entry("Alice", "open", 4),    // Alice abandons 1 → anomaly
            Entry("Bob", "close", 2),
            Entry("Charlie", "close", 3),
            Entry("Alice", "close", 4)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 1 },
            "Stress: many agents clean, one abandons a ticket — only that ticket is anomaly");
    }

    // Ticket 5 opened by two different agents — duplicate open is anomaly
    private static void TwoAgentsOpenSameTicket_IsAnomaly()
    {
        var log = new List<Tuple<string, string, int>>
        {
            Entry("A", "open", 5),
            Entry("B", "open", 5),   // duplicate open — anomaly
            Entry("A", "close", 5)
        };
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int> { 5 },
            "Stress: two agents open same ticket — duplicate open is anomaly");
    }

    // 10 agents each cleanly open and close their own ticket
    private static void LargeCleanLog_NoAnomalies()
    {
        var log = new List<Tuple<string, string, int>>();
        for (int i = 1; i <= 10; i++)
        {
            log.Add(Entry($"Agent{i}", "open", i));
        }
        for (int i = 1; i <= 10; i++)
        {
            log.Add(Entry($"Agent{i}", "close", i));
        }
        var result = new LogAnomalies().FindAnomalies(log);
        AssertAnomalies(result, new List<int>(),
            "Stress: 10 agents all clean → no anomalies");
    }
}
