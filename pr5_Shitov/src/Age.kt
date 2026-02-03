import java.lang.NumberFormatException
fun main()
{
    try {
        var num: Int
        println("Введите число: ")
        num = readln()!!.toInt()
        if (num < 0)
        {
            println("Ты еще не родился(число должно быть положительным)")
            return
        }
        if (num > 100)
        {
            println("Ты скорее всего врешь")
            return
        }
        when(num)
        {
            in 0..2 -> println("Младенец")
            in 3..6 -> println("Ребенок")
            in 7..15 -> println("Школьник")
            in 16..22 -> println("Студент")
            in 23..59 -> println("Взрослый")
            in 60..100 -> println("Пенсионер")
        }
    }catch (e:NumberFormatException){
        println("Ошибка, неверный формат числа")
    }
}