namespace lab_05.Request
{
    public class RequestQueue
    {
        public int Size { get; private set; } = 0;

        public bool IsEmpty() => Size == 0;

        public bool IsNotEmpty() => !IsEmpty();

        public void AddRequest() => Size++;

        public void RemoveRequest()
        {
            if (IsNotEmpty())
                Size--;
        }

        public void Clear() => Size = 0;
    }
}
