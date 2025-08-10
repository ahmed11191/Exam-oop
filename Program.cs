namespace Exam_oop
{ 
  
    public class Answer
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }

        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText = text;
        }

        public override string ToString()
        {
            return $"{AnswerId}. {AnswerText}";
        }
    }


    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] Answers { get; set; }
        public int RightAnswerId { get; set; }

        public Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        public abstract void Display();

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public int CompareTo(Question other)
        {
            return this.Mark.CompareTo(other.Mark);
        }

        public override string ToString()
        {
            return $"{Header}: {Body} (Mark: {Mark})";
        }
    }

    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int mark)
            : base(header, body, mark)
        {
            Answers = new Answer[]
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };
        }

        public override void Display()
        {
            Console.WriteLine(ToString());
            foreach (var ans in Answers)
            {
                Console.WriteLine(ans);
            }
        }
    }


    public class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, int mark, Answer[] answers)
            : base(header, body, mark)
        {
            Answers = answers;
        }

        public override void Display()
        {
            Console.WriteLine(ToString());
            foreach (var ans in Answers)
            {
                Console.WriteLine(ans);
            }
        }
    }


    public abstract class Exam
    {
        public TimeSpan TimeOfExam { get; set; }
        public int NumberOfQuestions { get; set; }
        public List<Question> Questions { get; set; } = new List<Question>();
        public string ExamTitle { get; set; }

        public Exam(TimeSpan time, string title)
        {
            TimeOfExam = time;
            ExamTitle = title;
        }

        public void AddQuestion(Question q)
        {
            Questions.Add((Question)q.Clone());
            NumberOfQuestions = Questions.Count;
        }

        public abstract void ShowExam();
    }


    public class FinalExam : Exam
    {
        public FinalExam(TimeSpan time, string title) : base(time, title) { }

        public override void ShowExam()
        {
            Console.WriteLine($"\n--- Final Exam: {ExamTitle} ---");
            Console.WriteLine($"Duration: {TimeOfExam}. Number of Questions: {NumberOfQuestions}\n");

            int totalMarks = 0, obtained = 0;

            foreach (var q in Questions)
            {
                q.Display();
                Console.Write("Enter your answer id: ");
                int choice = int.Parse(Console.ReadLine());

                totalMarks += q.Mark;
                if (choice == q.RightAnswerId)
                {
                    obtained += q.Mark;
                }
            }

            Console.WriteLine($"\nTotal Marks: {totalMarks}");
            Console.WriteLine($"Obtained Marks: {obtained}");
            double percentage = totalMarks > 0 ? (obtained * 100.0 / totalMarks) : 0;
            Console.WriteLine($"Grade: {percentage:F2}%");
        }
    }

 
    public class PracticalExam : Exam
    {
        public PracticalExam(TimeSpan time, string title) : base(time, title) { }

        public override void ShowExam()
        {
            Console.WriteLine($"\n--- Practical Exam: {ExamTitle} ---");
            Console.WriteLine($"Duration: {TimeOfExam}. Number of Questions: {NumberOfQuestions}\n");

            foreach (var q in Questions)
            {
                q.Display();
                Console.Write("Enter your answer id: ");
                int choice = int.Parse(Console.ReadLine());

                Console.WriteLine("Correct Answer: ");
                foreach (var ans in q.Answers)
                {
                    if (ans.AnswerId == q.RightAnswerId)
                    {
                        Console.WriteLine(ans);
                    }
                }
            }
        }
    }

    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam SubjectExam { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }

        public void CreateFinalExam(TimeSpan time, string title)
        {
            SubjectExam = new FinalExam(time, title);
        }

        public void CreatePracticalExam(TimeSpan time, string title)
        {
            SubjectExam = new PracticalExam(time, title);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
   
            Console.Write("Please enter the type of exam {1 for Practical | 2 for Final}: ");
            int examType = int.Parse(Console.ReadLine());

            Console.Write("Enter Subject Id: ");
            int subjectId = int.Parse(Console.ReadLine());
            Console.Write("Enter Subject Name: ");
            string subjectName = Console.ReadLine();

            Subject subj = new Subject(subjectId, subjectName);

  
            Console.Write("Enter Exam Title: ");
            string title = Console.ReadLine();
            Console.Write("Enter Exam Duration in minutes: ");
            int minutes = int.Parse(Console.ReadLine());

            if (examType == 1)
                subj.CreatePracticalExam(TimeSpan.FromMinutes(minutes), title);
            else
                subj.CreateFinalExam(TimeSpan.FromMinutes(minutes), title);

         
            Console.Write("How many questions do you want to add? ");
            int qCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < qCount; i++)
            {
                Console.WriteLine($"\nAdding Question #{i + 1}");
                int qType;
                if (examType == 1)
                {
                    qType = 1; 


                }
                else
                {
                    Console.Write("Please Enter the type of Question (1 for MCQ | 2 for True/False): ");
                    qType = int.Parse(Console.ReadLine());
                }

                if (qType == 1)
                {
                    Console.WriteLine("MCQ Question");
                    Console.Write("Please Enter Question body: ");
                    string body = Console.ReadLine();
                    Console.Write("Please enter Question mark: ");
                    int mark = int.Parse(Console.ReadLine());

                    Console.WriteLine("Choices of Question");
                    Console.Write("How many choices? ");
                    int chCount = int.Parse(Console.ReadLine());
                    Answer[] answers = new Answer[chCount];
                    for (int j = 0; j < chCount; j++)
                    {
                        Console.Write($"Please Enter choice number {j + 1}: ");
                        answers[j] = new Answer(j + 1, Console.ReadLine());
                    }

                    MCQQuestion mcq = new MCQQuestion($"Q{i + 1}", body, mark, answers);
                    Console.Write("Please Enter Right Answer Id: ");
                    mcq.RightAnswerId = int.Parse(Console.ReadLine());
                    subj.SubjectExam.AddQuestion(mcq);
                }
                else
                {
                    Console.WriteLine("True/False Question");
                    Console.Write("Please Enter Question body: ");
                    string body = Console.ReadLine();
                    Console.Write("Please enter Question mark: ");
                    int mark = int.Parse(Console.ReadLine());

                    TrueFalseQuestion tf = new TrueFalseQuestion($"Q{i + 1}", body, mark);
                    Console.Write("Please Enter Right Answer Id (1=True | 2=False): ");
                    tf.RightAnswerId = int.Parse(Console.ReadLine());
                    subj.SubjectExam.AddQuestion(tf);
                }
            }

       
            subj.SubjectExam.ShowExam();

            Console.WriteLine("\nExam finished. Press any key to exit.");
            Console.ReadKey();
        }
    }
}