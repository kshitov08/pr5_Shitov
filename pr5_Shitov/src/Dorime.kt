import java.lang.NumberFormatException
fun main()
{
    try {
        var x: Double
        var y: Double
        y = 0.0
        println("Введите значение x")
        x = readln()!!.toDouble()
        when
        {
            (x > 1.1) ->
            {
                y = 9 - x
                print("Функция равна: F(x) = $y")
            }
            (x < -1.1) ->
            {
                y = (Math.sin(3 * x))/(Math.pow(x, 4.0) + 1)
                print("Функция равна: F(x) = $y")
            }
        }
    }catch (e:NumberFormatException){
        println("Ошибка, неверный формат числа")
    }
}