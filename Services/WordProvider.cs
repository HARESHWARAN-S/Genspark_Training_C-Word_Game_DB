using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordGame.Services
{
class WordProvider
{
    //predefined set of words which will be the hidden word
    private string[] Words = new string[]
    {
        "apple","brave","chair","dream","eagle","flame","grape","house","input","joker",
        "knife","lemon","magic","noble","ocean","piano","queen","river","stone","table",
        "uncle","vivid","wheat","xenon","youth","zebra","adore","blaze","crane","dodge",
        "elite","frost","giant","hover","irony","jolly","karma","liver","mango","nerve",
        "olive","pride","quick","rider","shiny","trend","urban","vapor","whale","yield",
        "zesty","angle","baker","cable","delta","eager","fable","glide","honey","ideal",
        "jewel","kneel","laser","maker","naval","organ","panel","quest","relay","scale",
        "tease","upper","vocal","worry","xylem","young","zonal","abide","beach","crown",
        "drift","enter","frame","grain","heart","index","joint","known","light","model",
        "north","offer","press","round","sound","track","under","value","world","write"
    };
    public string GetRandomWord()
    {
        Random rand = new Random();
        int MissingWordPosition = rand.Next(0,101);
        string MissingWord = Words[MissingWordPosition];
        return MissingWord;  
    }

}
}