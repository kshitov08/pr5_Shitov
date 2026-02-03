import java.lang.NumberFormatException
fun main()
{
    try {
    var a: Double
    var b: Double
    println("Введите первое число")
    a = readln()!!.toDouble()
    println("Введите второе число")
    b = readln()!!.toDouble()
    if (a > b)
    {
        a = a + 1
        println(a)
    }
    else if (b > a)
    {
        b = b + 1
        println(b)
    }
    else
    {
        a = a * a * a
        println("Числа равны. A = $a")
    }
    }catch (e:NumberFormatException){
        println("Ошибка, неверный формат числа")
    }
}