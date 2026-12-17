namespace Implementation
{
    public class Day08
    {
        public string Solve(List<string> input, bool second = false)
        {
            var passwordSeedList = input[0].Split(": ")[1].ToList();
            var passwordStart = (second ? 100000000000000 : 0) + int.Parse(input[1].Split(": ")[1]);
            var passwordLength = int.Parse(input[2].Split(": ")[1]);
            var passwordSeedListCount = (int)Math.Sqrt((passwordStart + passwordLength) * 2) * 2;

            long n = passwordSeedListCount / 2;
            long offset = n - passwordSeedList.Count;
            long letterCount = (n * (n+1) / 2) -offset;

            var i = 0;
            while(passwordSeedList.Count <= passwordSeedListCount)
            {
                i++;
                foreach(var c in this.GetNewString(passwordSeedList, i, i))
                {
                    passwordSeedList.Add(c);
                }
            }

            var resultQueue = new Queue<char>();
            while(true)
            {
                foreach(var c in this.GetNewString(passwordSeedList, n, n))
                {
                    letterCount++;
                    if(letterCount == passwordStart + passwordLength)
                    {
                        return string.Join("", resultQueue.ToList());
                    }
                    resultQueue.Enqueue(c);
                    if(resultQueue.Count>passwordLength)
                    {
                        resultQueue.Dequeue();
                    }
                }
                n++;
            }
        }
        private IEnumerable<char> GetNewString(List<char> passwordSeedList, long start, long length)
        {
            for(long i = length-1; i >=0; i--)
            {
                yield return passwordSeedList[(int)(start+i-1)];
            }
        }
    }
}