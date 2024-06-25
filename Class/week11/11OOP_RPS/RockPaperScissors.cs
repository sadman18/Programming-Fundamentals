namespace _11OOP_RPS
{

    public enum Hand
    {
        rock  = 0, paper = 1, scissors = 2,
    }

    public class RockPaperScissors
    {
        private Random r;
        public Hand Me { get; set; }
        public Hand PC { get; set; }
        public int ScoreMe { get; set; }
        public int ScorePC { get; set; }

        public RockPaperScissors()
        {
            r = new Random();
        }
        public string Turn()
        {

            PC = (Hand)r.Next(0, 3);
            string result = "";

            if ((Me == Hand.rock && PC == Hand.scissors) ||
            (Me == Hand.rock && PC == Hand.scissors) ||
            (Me == Hand.rock && PC == Hand.scissors))
            {
                ScorePC++;
                result = $"Computer: {PC} --> I win";

            }
        }

        public override string ToString()
        {
            return $"{ScoreMe} = {ScorePC}";
        }


    }



}
