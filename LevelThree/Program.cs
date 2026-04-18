using System;
using System.Collections.Generic;

//========================================
//TOP-LEVEL STATEMENTS(The Game Engine)
//========================================

Console.WriteLine("---------SYSTEM BOOT: MULTIPLE TARGETS ENFORCED----------");
//1. A CONSTANT (It can't be changed anywhere)
const int MaxHackSkill=50;
int myHackSkill=23;

Console.WriteLine($"Max Skill Allowed: {MaxHackSkill} | Current Skill: {myHackSkill}");

//The List(dynamic array of objects)
List<TargetServer> missionTargets = new List<TargetServer>();
//placing objects in the list directly
missionTargets.Add(new TargetServer("Home_router",1));
missionTargets.Add(new TargetServer("swiss_bankRouter",34));
missionTargets.Add(new TargetServer("SBI_BankServer",20));
missionTargets.Add(new TargetServer("Madam_router",23));

//automating breach oon all these server using foreach loop
foreach(TargetServer target in missionTargets)
{
    target.AttemptBreach(myHackSkill);
}
class TargetServer
{
    public string Name {get; set;}
    public int SecurityLevel {get; set;}
    public bool IsHacked {get; set;}

    public TargetServer(string name, int securityLevel)
    {
        Name = name;
        SecurityLevel = securityLevel;
        IsHacked  = false;
    }

    public void AttemptBreach(int hackerSkill)
    {
        Console.WriteLine($"Initiating breach on {Name} (Sec: {SecurityLevel}).....");

        if(hackerSkill>SecurityLevel)
        {
            Console.WriteLine("CRACKED SUCCESSFULYY..");

        }
        else
        {
            Console.WriteLine("BREACH FAILED...Skill is too low");

        }

    }
}
