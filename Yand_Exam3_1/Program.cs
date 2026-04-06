using System.Collections;

string InTxt = Console.ReadLine();

InTxt = InTxt.Trim();
InTxt = InTxt.Replace("  ", " ");
int count = 0;
for (int i=0; i < InTxt.Length; i++)
{
    if (InTxt[i] == ' ')
    {
        count++;
    }
}
string[] buffer = InTxt.Split(' ');
string OutTxt="";
int count1 = 0;
int count2 = 0;
bool world=false;
for (int i = 0; i < count+1; i++)
{
    count1 = 0;
    count2 = 0;
    world = false;
    for (int j = 0; j < buffer[i].Length; j++)
    {

        if (buffer[i][j] == (char)39)
        {
            if (world==false)
            {
                count1++;
            }
            else
            {
                count2++;
            }
        }
        else
        {
            world = true;
        }
            
        
        
    }
    if (buffer[i].Length > (count1 * 2 + count2 * 2))
    { OutTxt += buffer[i].Substring(count1 * 2, buffer[i].Length - (count1 + count2)*2); }

}
    Console.WriteLine(OutTxt);
