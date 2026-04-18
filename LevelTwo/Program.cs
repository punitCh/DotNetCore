using System;

//====================================================
//TOP-LEVEL STATEMENTS (The Execution)

Console.WriteLine("---------SYSTEM BOOT: LEVEL 2 ENFORCED--------");

int myHackerSkill = 3;

TargetServer localRouter = new TargetServer("Home Router", 1);
TargetServer BankRouter = new TargetServer("Bank Router", 5);

localRouter.AttemptBreach(myHackerSkill);
BankRouter.AttemptBreach(myHackerSkill);

//The Class(Blueprint)
//We are defining what a "TargetServer" looks like, but we aren't creating any actual servers yet.
class TargetServer
{
    //Properties: the data the server holds
    public string Name {get; set; }
    public int SecurityLevel {get; set; }
    public bool IsHacked {get; set; } 

    //Constructor: The setup function that runs the moment we create an Object of the class TargetServer
    public TargetServer(String name, int securityLevel)
    {
        Name = name;
        SecurityLevel = securityLevel;
        IsHacked = false; //Always it starts with un-hacked
    }
    //Methods: The action the server can perform or have been performed on it
    public void AttemptBreach(int hackerSkill)
    {
        Console.WriteLine($"\n Initiating Breach on {Name} (Security Level): {SecurityLevel}");

        if(hackerSkill>SecurityLevel)
        {
            IsHacked = true;
            Console.WriteLine("Server is breach SUCCESSFULL. Root access granted");

        }
        else
        {
            Console.WriteLine("Breach FAILED. Your skill is too low");
        }
    }
}