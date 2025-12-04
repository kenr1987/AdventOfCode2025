// See https://aka.ms/new-console-template for more information

using Aoc2024Day01.Day1;
using Aoc2024Day01.Day2;
using Aoc2024Day01.Day3;
using Aoc2024Day01.Day4;

// var day1 = new Day1();
// var password = day1.GetPassword();
// var password2 = day1.GetPassword2();
// Console.WriteLine($"Solution for day 1. Password: {password}");
// Console.WriteLine($"Solution for day 1 with 0X434C49434B method. Password: {password2}");
//
// var day2 = new Day2();
//
//
//
// var day3 = new Day3();
// var maxJoltageTwoBatteries = day3.GetMaxOutputTwoBatteries();
// var maxJoltageTwelveBatteries = day3.GetMaxOutputTwelveBatteries();
// Console.WriteLine($"total output joltage 2 batteries: {maxJoltageTwoBatteries}");
// Console.WriteLine($"total output joltage 12 batteries: {maxJoltageTwelveBatteries}");


var day4 = new Day4();
var accesiblePaperRolls = day4.GetAccesiblePaperRolls();
var accesiblePaperRollsContinuouslyRemoving = day4.GetAccesiblePaperRollsContinuouslyRemoving();
Console.WriteLine($"Accesible Paper Rolls (less than 4 adjacent): {accesiblePaperRolls}");
Console.WriteLine($"Accesible Paper Rolls (less than 4 adjacent, continuously removing): {accesiblePaperRollsContinuouslyRemoving}");
