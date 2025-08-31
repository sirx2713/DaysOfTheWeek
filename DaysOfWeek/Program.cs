// See https://aka.ms/new-console-template for more information

//Input
//Numbers

//Process
//Check if number is aligning with days of the week

//Output
//Day of the week

//Input
Console.Write("Enter the day number: ");
var dayNumb = Convert.ToInt32(Console.ReadLine());
string dayName;


//Processing
switch (dayNumb)
{   
    case 0:
        dayName = "Sunday";
        break;
    case 1:
        dayName = "Monday";
        break;
    case 2:
        dayName = "Tuesday";
        break;
    case 3:
        dayName = "Wednesday";
        break;
    case 4:
        dayName = "Thursday";
        break;
    case 5:
        dayName = "Friday";
        break;
    case 6:
        dayName = "Saturday";
        break;
    default:
        dayName = dayNumb.ToString() + " is an invalid day number!";
        break;
}

//Output
Console.WriteLine(dayName);