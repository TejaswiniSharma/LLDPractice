namespace LLDPractice;
public class DLLNode
{
    public int Key { get; set; }
    public int Value { get; set; }
    public DLLNode Prev { get; set; }
    public DLLNode Next { get; set; }

    public DLLNode(int k, int v, DLLNode p = null, DLLNode n = null)
    {
        Key = k;  
        Value = v;
        Prev = p;
        Next = n;
    }
}

public class LRUPractice
{
    private Dictionary<int, DLLNode> Map { get; }
    private DLLNode head;
    private DLLNode tail;
    private int capacity;
    
    public LRUPractice(int cap)
    {
        Map = new Dictionary<int, DLLNode>();
        head = new DLLNode(0, 0);
        tail = new DLLNode(0, 0);
        head.Next = tail;
        tail.Prev = head;
        capacity = cap;
    }

    public int Get(int key)
    {
        //Whenever i am trying to fetch it, i should also move it to end of the list.
        if (Map.TryGetValue(key, out var result))
        {
            int res = result.Value;
            Remove(result);
            AddAtEnd(result);
            return res;
        }
        return -1;
    }

    public void Put(int key, int value)
    {
        //if element is not present, we add it to the end of the list. 
        //if yes, i update and add it at the end. 
        //If after addig the new node, if we exceed capacity remove front node;
        if (Map.TryGetValue(key, out var node))
        {
            node.Value = value;
            Remove(node);
            AddAtEnd(node);
            return;
        }
        var newNode = new DLLNode(key, value);
        Map[key] = newNode;
        AddAtEnd(newNode);
        if (Map.Count > capacity)
        {
            Map.Remove(head.Next.Key);
            Remove(head.Next);
        }
        Console.WriteLine("LRU Updated : "+Map.Count);
        Console.WriteLine("Most recently used: " + tail.Prev.Key);
        Console.WriteLine("Least recently used: " + head.Next.Key);
    }

    public void AddAtEnd(DLLNode node)
    {
        var temp = tail.Prev;
        tail.Prev = node;
        node.Next = tail;
        temp.Next = node;
        node.Prev = temp;
    }

    public void Remove(DLLNode node)
    {
        node.Prev.Next = node.Next;
        node.Next.Prev = node.Prev;
    }
}