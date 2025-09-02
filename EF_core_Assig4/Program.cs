using EF_core_Assig4.context;
using EF_core_Assig4.inheritance;

namespace EF_core_Assig4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using InheritanceContext context = new InheritanceContext();
            //student st = new student()
            //{
            //    username = "student1",
            //    email = "studen@gmail.com",
            //    password = 123,
            //    stud_id = 1,
            //    stud_name = "youssef"

            //};
            //professor pf = new professor()
            //{
            //    username = "professor1",
            //    email="prof@gamil",
            //    password = 456,
            //    prof_id = 1,
            //    prof_name = "ahmed"
            //};

            //TPC هيعمل بس 2 تابول ال concrete table فقط
            //TPH هيعمل تابول واحد بس هيجمع كل ال colums 
            //في تابول واحد
            // TPT  هيعمل تابول لكل واحد

            #region tpc
            //context.students.Add(st);
            //context.professors.Add(pf);
            //Console.WriteLine(context.SaveChanges());
            //var x = context.students.FirstOrDefault();
            //var y = context.professors.FirstOrDefault();

            //Console.WriteLine(x.stud_name);
            //Console.WriteLine(y.prof_name); 
            #endregion
            #region TPH
            //context.Add(st);
            //context.Add(pf);
            //Console.WriteLine(context.SaveChanges());
            //var result = from u in context.users
            //             select u;
            //foreach (var u in result.OfType<student>())
            //{
            //    Console.WriteLine($"name: {st.stud_name}, email: {st.email}");
            //}
            //foreach (var u in result.OfType<professor>())
            //{
            //    Console.WriteLine($"name: {pf.prof_name}, email: {pf.email}");
            //} 
            #endregion
            #region TPT
            //context.Add(st);
            //context.Add(pf);
            //Console.WriteLine(context.SaveChanges());
            //var x = context.students.FirstOrDefault();
            //var y = context.professors.FirstOrDefault();
            //Console.WriteLine($"name: {x.username},email: {x.email}");
            //Console.WriteLine($"name: {y.username},email: {y.email}"); 
            #endregion

            #region local
            //local مهمتها بعمل تيست عندى مليش علاقه ب داتابيس 
            // true لو شيلتها انا كده ببعت ركويست ل داتابيس فطلع 
            //var result = context.users.Local.Any(u => u.email != null);
            //Console.WriteLine(result);
            //result = context.users.Any(u => u.email != null);
            //Console.WriteLine(result); 
            #endregion
        }
    }
}
