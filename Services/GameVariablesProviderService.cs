using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Services
{
    internal class GameVariablesProviderService
    {
        public GameVariablesProviderService() { }

        public int GetScore(Diffs dif, bool WasFollowed)
        {
            switch (dif)
            {
                case Diffs.Easy:
                    {
                        if(WasFollowed) return 10;
                        return 5;
                    }
                case Diffs.Normal:
                    {
                        if (WasFollowed) return 20;
                        return 10;
                    }
                case Diffs.Hard:
                    {
                        if (WasFollowed) return 30;
                        return 15;
                    }
            }

            throw new Exception("Указана неверная сложность");
        }

        public int GetUpdateEnvTime(Diffs dif)
        {
            switch (dif)
            {
                case Diffs.Easy:
                    {
                        return 20_000;
                    }
                case Diffs.Normal:
                    {
                        return 15_000;
                    }
                case Diffs.Hard:
                    {
                        return 10_000;
                    }
            }

            throw new Exception("Указана неверная сложность");
        }

        public string GetDifficultyText(Diffs dif)
        {
            switch (dif)
            {
                case Diffs.Easy:
                    {
                        return "Новичок";
                    }
                case Diffs.Normal:
                    {
                        return "Любитель";
                    }
                case Diffs.Hard:
                    {
                        return "Опытный";
                    }
            }
            throw new Exception("Указана неверная сложность");
        }
    }
}
