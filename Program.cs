//användare
//resuser, Dola baserade på roll
//logga in/logga ut
//Skapa använda som admin
//se schema, lämna in uppgifter, få uppgifter rättade med betyg


//IUser, 

using System.Collections;
using System.Diagnostics;
using App;



Schema2D testscema = new Schema2D();
string[] skrivschema = testscema.view_Schema2d;

//test till inlämning.
List<string> assinments_list = new List<string>();
assinments_list.Add("test");

//test 2 inlämning 
Dictionary<string, List<string>> assinment_uploaded = new Dictionary<string, List<string>>();



List<IUser> users = new List<IUser>();
users.Add(new Student("mikko@mail.com", "password"));
users.Add(new Student("eme@mail.com", "password"));
users.Add(new Student("zeke@mail.com", "password"));
users.Add(new Admin("admin", "admin"));
users.Add(new Teacher("teacher", "password"));
users.Add(new Student("arne", "arne"));





IUser? active_user = null;

bool running = true;
bool sec_running = true;

while (running)
{
    Console.Clear();

    if (active_user == null)
    {   
        System.Console.WriteLine("|------School System login:----|");
        System.Console.WriteLine("|-Please enter your Usernamn: -|");
        string? username = Console.ReadLine();
        if (string.IsNullOrEmpty(username))
        {
            Console.WriteLine("something went wrong");
            Console.ReadLine();
        }

        Console.Clear();
        System.Console.WriteLine("|------School System login:----|");
        System.Console.WriteLine("|-Please enter your Password: -|");
        string? password = Console.ReadLine();
        if (string.IsNullOrEmpty(password))
        {
            System.Console.WriteLine("Something went wrong");
            Console.ReadLine();
        }

        Console.Clear();

        foreach (IUser user in users)
        {
            if (user.TryLogin(username, password))
            {
                active_user = user;
                break;
            }
        }
        System.Console.WriteLine("logged in " + (active_user != null));
        Console.ReadLine();
    }
    else
    {
        Console.Clear();
        System.Console.WriteLine("|-------School System--------|");

        switch (active_user.GetRole())
        {
            case Role.Teacher:
                Console.WriteLine("|-------Welcome Teacher------|");
                break;
            case Role.Student:
                Console.WriteLine("|-------Welcome Student------|");
                break;
            case Role.Admin:
                Console.WriteLine("|-------Welcome Admin--------|");
                break;
            default: break;
        }

        if (active_user.IsRole(Role.Admin))
        {   System.Console.WriteLine("|----------------------------|");
            System.Console.WriteLine("|------logout to log out-----|");
            System.Console.WriteLine("|---schema to view schema----|");
            System.Console.WriteLine("|--editschema to edit schema-|");
            System.Console.WriteLine("|-adduser to create new user-|");
            System.Console.WriteLine("|--delete to delete users----|");
            System.Console.WriteLine("|----------------------------|");
            string? input_2 = Console.ReadLine();
            switch (input_2)
            {
                case "logout":
                    active_user = null;
                    break;
                case "schema":
                    testscema.DrawSchema2D();
                    Console.ReadLine();
                    break;
                case "editschema":
                    System.Console.WriteLine("Monday:");
                    string? schema_one_input = Console.ReadLine();
                    skrivschema[0] = schema_one_input!;
                    System.Console.WriteLine("Thuesday:");
                    string? schema_two_input = Console.ReadLine();
                    skrivschema[1] = schema_two_input!;
                    System.Console.WriteLine("Wednesday");
                    string? schema_three_input = Console.ReadLine();
                    skrivschema[2] = schema_three_input!;
                    System.Console.WriteLine("Thursday:");
                    string? schema_four_input = Console.ReadLine();
                    skrivschema[3] = schema_four_input!;
                    System.Console.WriteLine("Friday:");
                    string? schema_five_input = Console.ReadLine();
                    skrivschema[4] = schema_five_input!;
                    break;
                case "adduser":

                    System.Console.WriteLine("Add new user:");
                    System.Console.WriteLine("student to add new student");
                    System.Console.WriteLine("teacher to add new teacher");
                    string? newuser = Console.ReadLine();
                    switch (newuser)
                    {
                        case "student":
                            System.Console.WriteLine("Write the student email:");
                            string? new_student_email = Console.ReadLine();
                            System.Console.WriteLine("create a password");
                            string? new_student_password = Console.ReadLine();
                            users.Add(new Student(new_student_email, new_student_password));
                            break;
                        case "teacher":
                            System.Console.WriteLine("create a username");
                            string? new_teacher_username = Console.ReadLine();
                            System.Console.WriteLine("create a password");
                            string? new_teacher_password = Console.ReadLine();
                            users.Add(new Student(new_teacher_username, new_teacher_password));
                            break;
                    }
                    break;
                case "delete":

                    while (sec_running)
                    {
                        Console.Clear();
                        var students = users.OfType<Student>();
                        foreach (var student in students)
                        {
                            Console.WriteLine($"Student: {student.Email}");
                        }
                        var teachers = users.OfType<Teacher>();
                        foreach (var teacher in teachers)
                        {
                            System.Console.WriteLine($"Teacher {teacher.Username}");
                        }
                        System.Console.WriteLine("you want to delete a student or teacher?");
                        System.Console.WriteLine("exit to go back");
                        string delete_user = Console.ReadLine();
                        if (delete_user == "student")
                        {

                            string del_input_1 = Console.ReadLine();

                            var studentDelete = users.OfType<Student>().FirstOrDefault(s => s.Email == del_input_1);
                            if (studentDelete != null)
                            {
                                users.Remove(studentDelete);
                                Console.WriteLine("Student removed");
                            }

                        }
                        else if (delete_user == "teacher")
                        {
                            string del_input_1 = Console.ReadLine();

                            var teacherDelete = users.OfType<Teacher>().FirstOrDefault(s => s.Username == del_input_1);
                            if (teacherDelete != null)
                            {
                                users.Remove(teacherDelete);
                                System.Console.WriteLine("Teacher removed");
                            }
                        }
                        else if (delete_user == "exit")
                        {
                            sec_running = false;
                        }
                    }
                break;

            }
        }
        else if (active_user.IsRole(Role.Teacher))
        {
            System.Console.WriteLine("|----------------------------|");
            System.Console.WriteLine("|-----logout to log out------|");
            System.Console.WriteLine("|----schema to view schema---|");
            System.Console.WriteLine("|--editschema to edit schema-|");
            System.Console.WriteLine("|--work to manange assignemt-|");
            System.Console.WriteLine("|----------------------------|");
            string? input_3 = Console.ReadLine();
            switch (input_3)
            {
                
                case "logout":
                    active_user = null;
                break;

                case "schema":
                    testscema.DrawSchema2D();
                    Console.ReadLine();
                break;
                case "editschema":
                    System.Console.WriteLine("Monday:");
                    string? schema_one_input = Console.ReadLine();
                    skrivschema[0] = schema_one_input!;
                    System.Console.WriteLine("Thuesday:");
                    string? schema_two_input = Console.ReadLine();
                    skrivschema[1] = schema_two_input!;
                    System.Console.WriteLine("Wednesday:");
                    string? schema_three_input = Console.ReadLine();
                    skrivschema[2] = schema_three_input!;
                    System.Console.WriteLine("Thursday:");
                    string? schema_four_input = Console.ReadLine();
                    skrivschema[3] = schema_four_input!;
                    System.Console.WriteLine("Friday:");
                    string? schema_five_input = Console.ReadLine();
                    skrivschema[4] = schema_five_input!;
                break;
                case "work":
                    Console.Clear();
                    System.Console.WriteLine("|-------------School System-----------|");
                    System.Console.WriteLine("|---show to see uploaded assignments--|");
                    System.Console.WriteLine("|-edit to grade uploaded assignments-|");
                    System.Console.WriteLine("|-------------------------------------|");
                    System.Console.WriteLine("Student list:");
                    System.Console.WriteLine(" ");
                    foreach (var user in users)
                    {
                        if (user is Student student)
                        {
                            System.Console.WriteLine(student.Email);
                        }
                    }
                    System.Console.WriteLine(" ");
                    System.Console.WriteLine("write show to see student assignments:");
                    string? assiment_select = Console.ReadLine();

                    switch(assiment_select){

                    case "show":
                        System.Console.WriteLine("write student Email to see assignemt");
                        string? input_show_ass = Console.ReadLine();
                        if (assinment_uploaded.ContainsKey(input_show_ass))
                        {
                            System.Console.WriteLine($"Assignments from {input_show_ass}");
                            foreach (var item in assinment_uploaded[input_show_ass])
                            {
                                System.Console.WriteLine(item);
                            }
                        }
                            Console.ReadLine();
                        break;

                    case "edit":
                        System.Console.WriteLine("write student Email to see assignemt");
                        string? input_grade_ass = Console.ReadLine();
                            if (assinment_uploaded.ContainsKey(input_grade_ass))
                            {
                                System.Console.WriteLine($"Assignments from {input_grade_ass}");

                                var assignments = assinment_uploaded[input_grade_ass];
                                for (int i = 0; i < assignments.Count; i++)
                                {
                                    System.Console.WriteLine(assignments[i]);
                                    System.Console.WriteLine("You wish to grade this assignemt?");
                                    System.Console.WriteLine("y = yes");
                                    System.Console.WriteLine("n = no");
                                    string? input_grade_choice = Console.ReadLine();

                                    if (input_grade_choice == "y")
                                    {
                                        System.Console.WriteLine("write the grade you with to add");
                                        string? input_grade_grade = Console.ReadLine();
                                        assignments[i] = assignments[i] + "- Grade: " + input_grade_grade;
                                        System.Console.WriteLine("The grade was succefully updated");
                                        Console.ReadLine();
                                    }
                                    else if (input_grade_choice == "n")
                                    {
                                        break;
                                    }
                                    else if(input_grade_choice == "" || input_grade_choice == null)
                                    {
                                        System.Console.WriteLine("something went wrong");
                                    }

                                }
                            }
                        break;
                    }
                break;
            }
        }
        else if (active_user.IsRole(Role.Student))
        {
            System.Console.WriteLine("|----------------------------|");
            System.Console.WriteLine("|------logout to log out-----|");
            System.Console.WriteLine("|---schema to view schema----|");
            System.Console.WriteLine("|---upload to upload work----|");
            System.Console.WriteLine("|----------------------------|");
            string? input_4 = Console.ReadLine();
            switch (input_4)
            {
                case "logout":
                    active_user = null;
                    break;
                case "schema":
                    testscema.DrawSchema2D();
                    Console.ReadLine();
                    break;
                case "upload":
                    System.Console.WriteLine("Please add the assiment you wish to upload:");
                    string? upload_a = Console.ReadLine();
                    if (active_user is Student student)
                    {
                        assinment_uploaded[student.Email] = new List<string>();
                        assinment_uploaded[student.Email].Add(upload_a);
                        System.Console.WriteLine($"{student.Email} have uploaded {upload_a}");

                    }
                    else if (string.IsNullOrEmpty(upload_a))
                    {
                        System.Console.WriteLine("something went wrong");
                    }
                    Console.ReadLine();
                    break;
                case "show":

                    if (active_user is Student show_student)
                    {
                        if (assinment_uploaded.ContainsKey(show_student.Email))

                        System.Console.WriteLine("All of your uploads");
                        
                            foreach (var item in assinment_uploaded[show_student.Email])
                            {
                                System.Console.WriteLine(item);
                            }
                }
                

                break;
                



            }
        }
    }
    

}
