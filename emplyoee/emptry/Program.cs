using empdetail;

public class program
{
    public static void Main(string [] args){
    Employee emp1= new  Employee();
    Employee emp2= new Employee (2,"prachi",10000);
    emp1.showdetails();
    emp2.showdetails();        
    }
}