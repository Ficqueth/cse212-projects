public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    public void Insert(int value)
    {
        // TODO Start Problem 1
        // already in the tree, skip it
        if (value == Data)
            return;

        if (value < Data)
        {
            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    public bool Contains(int value)
    {
        // TODO Start Problem 2
        if (value == Data)
        {
            // found it
            return true;
        }

        if (value < Data)
        {
            // keep looking on the left
            if (Left is null)
                return false;
            else
                return Left.Contains(value);
        }
        else
        {
            // keep looking on the right
            if (Right is null)
                return false;
            else
                return Right.Contains(value);
        }
    }

    public int GetHeight()
    {
        // TODO Start Problem 4
        // height of each side, zero when there's no child
        var leftHeight = 0;
        if (Left is not null)
            leftHeight = Left.GetHeight();

        var rightHeight = 0;
        if (Right is not null)
            rightHeight = Right.GetHeight();

        // this node plus the taller side
        return 1 + Math.Max(leftHeight, rightHeight);
    }
}