namespace lab_01
{
    public class LCG
    {
        private ulong state;
        private const ulong a = 121;
        private const ulong c = 661;
        private const ulong m = 34;

        public LCG(ulong seed)
        {
            state = seed;
        }

        public ulong Next()
        {
            state = (a * state + c) % m;
            return state;
        }

        public int NextDigit()
        {
            return (int)(Next() % 10);
        }
    }
}
