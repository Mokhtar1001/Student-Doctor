using System;
using System.Collections.Generic;

namespace ExamSystem
{
    enum Difficulty { Easy, Medium, Hard }
    enum QuestionType { MultipleChoice, MultipleAnswers, TrueFalse }

    abstract class Question
    {
        public string Text { get; set; }
        public Difficulty Level { get; set; }
        public int Score { get; set; }
        public QuestionType Type { get; set; }
        public abstract bool CheckAnswer(List<int> answers);
        public abstract void ShowOptions();
    }

    class MultipleChoiceQuestion : Question
    {
        public List<string> Options { get; set; }
        public int CorrectAnswer { get; set; }

        public override bool CheckAnswer(List<int> answers)
        {
            return answers.Count == 1 && answers[0] == CorrectAnswer;
        }

        public override void ShowOptions()
        {
            for (int i = 0; i < Options.Count; i++)
                Console.WriteLine($"{i + 1}- {Options[i]}");
        }
    }

    class MultipleAnswersQuestion : Question
    {
        public List<string> Options { get; set; }
        public List<int> CorrectAnswers { get; set; }

        public override bool CheckAnswer(List<int> answers)
        {
            if (answers.Count != CorrectAnswers.Count) return false;
            foreach (var ans in answers)
            {
                if (!CorrectAnswers.Contains(ans)) return false;
            }
            return true;
        }

        public override void ShowOptions()
        {
            for (int i = 0; i < Options.Count; i++)
                Console.WriteLine($"{i + 1}- {Options[i]}");
        }
    }

    class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public override bool CheckAnswer(List<int> answers)
        {
            return answers.Count == 1 && ((answers[0] == 1 && CorrectAnswer) || (answers[0] == 2 && !CorrectAnswer));
        }

        public override void ShowOptions()
        {
            Console.WriteLine("1- True");
            Console.WriteLine("2- False");
        }
    }

    class ExamSystemProgram
    {
        private List<Question> allQuestions = new List<Question>();

        public List<Question> TeacherMode()
        {
            Console.WriteLine("Select difficulty: 1- Easy  2- Medium  3- Hard");
            string diffChoice = Console.ReadLine();
            Difficulty level = diffChoice == "2" ? Difficulty.Medium :
                               diffChoice == "3" ? Difficulty.Hard : Difficulty.Easy;

            Console.Write("Enter number of questions: ");
            if (!int.TryParse(Console.ReadLine(), out int questionCount))
            {
                Console.WriteLine("Invalid input.");
                return allQuestions;
            }

            for (int i = 0; i < questionCount; i++)
            {
                Console.WriteLine($"\nEntering question {i + 1}:");
                Console.WriteLine("Select question type: 1- Multiple Choice  2- Multiple Answers  3- True/False");
                string typeChoice = Console.ReadLine();

                QuestionType qType = typeChoice == "2" ? QuestionType.MultipleAnswers :
                                     typeChoice == "3" ? QuestionType.TrueFalse : QuestionType.MultipleChoice;

                Console.Write("Enter question text: ");
                string text = Console.ReadLine();

                Console.Write("Enter question score: ");
                if (!int.TryParse(Console.ReadLine(), out int score)) score = 1;

                Question q;

                if (qType == QuestionType.MultipleAnswers)
                {
                    var multiAnsQ = new MultipleAnswersQuestion
                    {
                        Text = text,
                        Level = level,
                        Score = score,
                        Type = qType,
                        Options = new List<string>(),
                        CorrectAnswers = new List<int>()
                    };

                    Console.Write("Enter number of options: ");
                    int.TryParse(Console.ReadLine(), out int optCount);
                    for (int j = 0; j < optCount; j++)
                    {
                        Console.Write($"Enter option {j + 1}: ");
                        multiAnsQ.Options.Add(Console.ReadLine());
                    }

                    Console.Write("Enter correct answers (comma separated): ");
                    foreach (var ans in Console.ReadLine().Split(','))
                    {
                        if (int.TryParse(ans.Trim(), out int ansNum))
                            multiAnsQ.CorrectAnswers.Add(ansNum);
                    }

                    q = multiAnsQ;
                }
                else if (qType == QuestionType.TrueFalse)
                {
                    var tfQ = new TrueFalseQuestion
                    {
                        Text = text,
                        Level = level,
                        Score = score,
                        Type = qType
                    };

                    Console.Write("Enter correct answer (1 for True, 2 for False): ");
                    int.TryParse(Console.ReadLine(), out int correct);
                    tfQ.CorrectAnswer = correct == 1;

                    q = tfQ;
                }
                else
                {
                    var mcQ = new MultipleChoiceQuestion
                    {
                        Text = text,
                        Level = level,
                        Score = score,
                        Type = qType,
                        Options = new List<string>()
                    };

                    Console.Write("Enter number of options: ");
                    int.TryParse(Console.ReadLine(), out int optCount);
                    for (int j = 0; j < optCount; j++)
                    {
                        Console.Write($"Enter option {j + 1}: ");
                        mcQ.Options.Add(Console.ReadLine());
                    }

                    Console.Write("Enter correct option number: ");
                    int.TryParse(Console.ReadLine(), out int correct);
                    mcQ.CorrectAnswer = correct;

                    q = mcQ;
                }

                allQuestions.Add(q);
            }

            return allQuestions;
        }

        public int StudentMode()
        {
            if (allQuestions.Count == 0)
            {
                Console.WriteLine("No questions available.");
                return 0;
            }

            Console.WriteLine($"Exam date: {DateTime.Now}");
            Console.WriteLine("Select difficulty: 1- Easy  2- Medium  3- Hard");
            string diffChoice = Console.ReadLine();
            Difficulty level = diffChoice == "2" ? Difficulty.Medium :
                               diffChoice == "3" ? Difficulty.Hard : Difficulty.Easy;

            Console.Write("Enter number of questions: ");
            if (!int.TryParse(Console.ReadLine(), out int questionCount))
            {
                Console.WriteLine("Invalid input.");
                return 0;
            }

            var examQuestions = allQuestions.FindAll(q => q.Level == level);
            if (examQuestions.Count < questionCount)
            {
                Console.WriteLine("Not enough questions for this difficulty.");
                return 0;
            }

            int totalScore = 0;
            int obtainedScore = 0;
            Random rand = new Random();
            var selectedQuestions = new List<Question>();

            while (selectedQuestions.Count < questionCount)
            {
                var q = examQuestions[rand.Next(examQuestions.Count)];
                if (!selectedQuestions.Contains(q))
                    selectedQuestions.Add(q);
            }

            foreach (var q in selectedQuestions)
            {
                Console.WriteLine($"\nQuestion: {q.Text} (Score: {q.Score}) [{q.Level}] Type: {q.Type}");
                q.ShowOptions();

                Console.Write("Enter your answer: ");
                var answers = new List<int>();
                foreach (var ans in Console.ReadLine().Split(','))
                {
                    if (int.TryParse(ans.Trim(), out int ansNum))
                        answers.Add(ansNum);
                }

                if (q.CheckAnswer(answers))
                    obtainedScore += q.Score;

                totalScore += q.Score;
            }

            Console.WriteLine($"\nYour score: {obtainedScore} / {totalScore}");
            return obtainedScore;
        }
    }

    class Program
    {
        static void Main()
        {
            var system = new ExamSystemProgram();

            while (true)
            {
                Console.WriteLine("\nSelect mode: 1- Teacher  2- Student  3- Exit");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    system.TeacherMode();
                }
                else if (choice == "2")
                {
                    system.StudentMode();
                }
                else if (choice == "3")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
        }
    }
}