
// # Action Log Anomalies

// You are given an action log, `log`, from a tech support system. Each entry is a tuple `[agent, action, ticket_number]`, where the ticket number is a positive integer, the agent is a string, and the action is `"open"` or `"close"`. The log is sorted chronologically.

// Your goal is to find all the tickets with _anomalies_, in any order. A ticket **doesn't** have anomalies if:

// - It is opened and closed once, in that order.
// - The opening and closing agent is the same.
// - The agent didn't do any action for a different ticket between opening and closing.

// Example 1: log = [
//     ["Dwight", "close", 2],
//     ["Dwight", "open", 2],
//     ["Drew", "open", 32],
//     ["Drew", "close", 32],
//     ["Drew", "open", 32],
//     ["Drew", "close", 32],
//     ["Susa", "open", 7],
//     ["Jo", "close", 7],
//     ["Susa", "open", 33],
//     ["Jo", "open", 8],
//     ["Jo", "open", 36],
//     ["Jo", "close", 8],
//     ["Susa", "close", 33]
// ]
// Output: [2, 32, 7, 8, 36]
// Explanation:
// - 2 was closed before it was opened.
// - 32 was opened multiple times.
// - 7 was opened and closed by different agents.
// - 8 was opened and closed, but the agent did something in between.
// - 36 was not closed.

// Example 2: log = [["Alice", "open", 1], ["Alice", "close", 1]]
// Output: []
// Explanation: The ticket was opened and closed once, in order, by the same agent.

// Example 3: log = [["Alice", "open", 1], ["Alice", "open", 1]]
// Output: [1]
// Explanation: The ticket was opened multiple times.

// Example 4: log = [
//     ["Drew", "open", 32],
//     ["Drew", "close", 2],
//     ["Drew", "close", 32]
// ]
// Output: [2, 32]
// Explanation:
// - 2 was closed without being opened
// - 32 was opened but Drew did another action (closing ticket 2) before closing it

// Example 5: log = [
//     ["Dwight", "close", 2],
//     ["Dwight", "open", 2],
//     ["Drew", "open", 32],
//     ["Drew", "open", 2],
//     ["Drew", "close", 32]
// ]
// Output: [2, 32]
// Explanation:
// - 2 was closed before being opened, and later opened by a different agent
// - 32 was opened but Drew did another action (opening ticket 2) before closing it


// Constraints:

// - `0 ≤ log.len
// - Each `ticket_number` is a positive integer less than `10^6`
// - Each `agent` is a non-empty string
// - Each `action` is either `"open"` or `"close"`
// - The log is sorted chronologically


public enum TICKET_STATUS
{
    OPEN,
    CLOSED,
    ANOMALY
}

public class LogAnomalies
{
    public List<int> FindAnomalies(List<Tuple<string, string, int>> logs)
    {
        HashSet<int> anomalies = new HashSet<int>();
        Dictionary<int, TICKET_STATUS> ticketStatus = new Dictionary<int, TICKET_STATUS>();
        Dictionary<int, string> openTickets = new Dictionary<int, string>();
        Dictionary<string, int> agentTicketMap = new Dictionary<string, int>();
        HashSet<int> processedTickets = new HashSet<int>();

        foreach (var log in logs)
        {
            var agent = log.Item1;
            var action = log.Item2;
            var ticketNumber = log.Item3;
            //If ticket is already processed, 
            if(processedTickets.Contains(ticketNumber))
            {
                anomalies.Add(ticketNumber);
                continue;
            }
            //If ticket is already marked as anamoly, add it to anomalies.
            if(ticketStatus.TryGetValue(ticketNumber, out var status))
            {
                if(status == TICKET_STATUS.ANOMALY)
                {
                   anomalies.Add(ticketNumber);
                   continue;
                }
            }

            //If agent acts on a different ticket than the one they have open, the open ticket is an anomaly.
            if(agentTicketMap.ContainsKey(agent) && agentTicketMap[agent] != ticketNumber)
            {
                anomalies.Add(agentTicketMap[agent]);
                agentTicketMap.Remove(agent);
            }

            //If action is closed, but there is no ticket for it in openTickets, add it to anomalies.
            if(action == "close" && !openTickets.ContainsKey(ticketNumber))
            {
                anomalies.Add(ticketNumber);
                continue;
            }

              //action == close but agent is not the one who opened the ticket.
            if(action == "close" && openTickets.ContainsKey(ticketNumber) && openTickets[ticketNumber] != agent)
            {
                    anomalies.Add(ticketNumber);
                    continue;
            }

            //If ticket is already open (by any agent), flag it as a duplicate open.
            if(action == "open" && openTickets.ContainsKey(ticketNumber))
            {
                anomalies.Add(ticketNumber);
                continue;
            }

            //If action is open, and agent is already associated with a ticket, add the ticket number to anomalies.
            if(action == "open" && agentTicketMap.ContainsKey(agent))
            {
                anomalies.Add(agentTicketMap[agent]);
                agentTicketMap.Remove(agent);
            }

            //If action is open, add it to openTickets and agentTicketMap.
            if(action == "open" && !openTickets.ContainsKey(ticketNumber) && !agentTicketMap.ContainsKey(agent))
            {
                openTickets.Add(ticketNumber, agent);
                agentTicketMap.Add(agent, ticketNumber);
            }

            if(action == "close")
            {
                processedTickets.Add(ticketNumber);
                openTickets.Remove(ticketNumber);
                agentTicketMap.Remove(agent);
            }
        }

        //After loop, check if any ticket is still open.
        foreach (var ticket in openTickets)
        {
            anomalies.Add(ticket.Key);
        }

        return anomalies.ToList();
    }
}

