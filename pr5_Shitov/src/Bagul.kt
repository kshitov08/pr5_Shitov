import java.lang.NumberFormatException
fun main()
{
    try {
        var num: Int
        println("Введите число: ")
        num = readln()!!.toInt()
        if (num > 9 || num < 0)
        {
            println("Ошибка, число должно быть от 0 до 9")
            return
        }
        when (num) {
            0 -> println("Ноль")
            1 -> println("Один")
            2 -> println("Два")
            3 -> println("Три")
            4 -> println("Четыре")
            5 -> println("Пять")
            6 -> println("Шесть")
            7 -> println("Семь")
            8 -> println("Восемь")
            9 -> println("Девять")
        }
    }catch (e:NumberFormatException){
        println("Ошибка, неверный формат числа")
    }
}