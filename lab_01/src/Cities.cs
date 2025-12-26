namespace lab_01
{
    public static class Cities
    {
        public enum City
        {
            Istanbul = 0,
            Moscow = 1,
            Paris = 2,
            London = 3,
            Madrid = 4,
            Barcelona = 5,
            SaintPetersburg = 6,
            Rome = 7,
            Berlin = 8,
            Kyiv = 9
        }

        public static double GetLatitude(City city)
        {
            return city switch
            {
                City.Istanbul => 41.0082,
                City.Moscow => 55.7558,
                City.Paris => 48.8566,
                City.London => 51.5074,
                City.Madrid => 40.4168,
                City.Barcelona => 41.3851,
                City.SaintPetersburg => 59.9343,
                City.Rome => 41.9028,
                City.Berlin => 52.5200,
                City.Kyiv => 50.4501,
                _ => 0.0
            };
        }
    }
}
