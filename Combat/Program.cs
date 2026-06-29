using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Combat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int playerHp = 40;
            int enemyHp = 20;

            Random random = new Random();

            int playerAttack = 5;
            int enemyAttack = 7;

            int healAmount = 5;
            while(playerHp > 0 && enemyHp > 0)
            {
                Console.WriteLine("-- Player Turnn --");
                Console.WriteLine("player HP - " + playerHp + " || Enemy HP - " + enemyHp);
                Console.WriteLine("Enter 'a' to Attack or 'h' to heal");


                string choice = Console.ReadLine();
                
                if( choice == "a")
                {
                    enemyHp -= playerAttack;
                    Console.WriteLine("Player atacked and deal " + playerAttack + " demage!! ");
                }
                else
                {
                    playerHp += healAmount;
                    Console.WriteLine("player has restroes" + healAmount + "points HP");
                }

                if(enemyHp > 0)
                {
                    Console.WriteLine("-- Enemy turn --");
                    Console.WriteLine("player HP - " + playerHp + " Enemy HP - " + enemyHp);


                    int enemyChoice = random.Next(0, 2);
                    if (enemyChoice == 0)
                    {
                        playerHp -= enemyAttack;
                        Console.WriteLine("Player HP has been deducted " + enemyAttack + "points");
                    }
                    else
                    {
                        enemyHp += healAmount;
                        Console.WriteLine("Enemy has been healed to " + enemyHp + " HP");
                    }
            }

                

            }
            if (playerHp > 0)
            {
                Console.WriteLine("Congratulations! You have Won!");
            }
            else
            {
                Console.WriteLine("You have lost to the enemy");
            }
        }
}
}
