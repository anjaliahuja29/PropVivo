// int attendence=78;
// if(attendence>=75)
// {
//     Console.WriteLine("eligible for exams");

// }
// else
// {
//     Console.WriteLine("attendence shortage");
// }
// string status=(attendence>=75)?"Pass":"detained";
// Console.WriteLine("you are"+status);
//string interpolation($"")
// var name="anjali";
// Console.WriteLine($"hello {name}");
//loops
// for(int i=1;i<=3;i++){
//     Console.WriteLine($"attempt{i}");
// }
// var battery=10;
// while(battery>0)
// {
//     Console.WriteLine($"your battery percentage is{battery}");
//     battery--;  //prestatement

// }
// string[] squads ={"quantum compilers","stark compilers","stark stack","binary marvels","vibranium core"};
// foreach(var squad in squads){
//     Console.WriteLine(squad);
// }
// Console.Write("enter your name:");
// string? name=Console.ReadLine();
// Console.Write("enter your birth year:");
// int.TryParse(Console.ReadLine(),out int birthYear);
// //string interpolation
// Console.WriteLine($"hi{name},you are roughly{2026-birthYear}years old");

var attempt=3;
start:
Console.WriteLine("enter your name");
string? name=Console.ReadLine();
if(string.IsNullOrEmpty(name))
{

attempt --;
if(attempt == 0){
    goto attemptCompleted;

}
else{
    Console.WriteLine($"YOU HAVE {attempt} attempt remain");
    }
    goto start;
}
year:
Console.Write("enter your birth year(yyyy)");
int.TryParse(Console.ReadLine(),out int birthYear);

Console.WriteLine($"hey {name}, you are roughly {DateTime.Now.Year - birthYear}years old");
attemptCompleted:
Console.WriteLine($"your all attempts are over.please try after some time.thank you");
