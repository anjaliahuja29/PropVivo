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
Console.Write("enter your name:");
string? name=Console.ReadLine();
Console.Write("enter your birth year:");
int.TryParse(Console.ReadLine(),out int birthYear);
//string interpolation
Console.WriteLine($"hi{name},you are roughly{2026-birthYear}years old");