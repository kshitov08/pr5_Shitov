import java.lang.NumberFormatException
fun main()
{
    try {
        var num: Int
        var ed: Int
        ed = 0
        println("Введите число: ")
        num = readln()!!.toInt()
        if (num > 999 || num < 100)
        {
            println("Число не трехзначное!!!")
            return
        }
        else
        {
            ed = num % 10
            when(ed)
            {
                1, 3, 5, 7, 9 -> println("Последняя цыфра числа $num нечетная($ed)")
                0, 2, 4, 6, 8 -> println("Последняя цыфра числа $num четная($ed)")
            }
        }
    }catch (e:NumberFormatException){
        println("Ошибка, неверный формат числа")
    }
}