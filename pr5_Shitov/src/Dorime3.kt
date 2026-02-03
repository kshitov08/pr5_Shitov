import java.lang.NumberFormatException
fun main()
{
    try {
        var p: Int
        var ch: Int
        var tr: Int
        var dv: Int
        var count: Int
        println("Введите кол-во пятерок")
        p = readln()!!.toInt()
        while(p < 0)
        {
            println("Не может быть меньше 0")
            p = readln()!!.toInt()
        }
        println("Введите кол-во четверок")
        ch = readln()!!.toInt()
        while(ch < 0)
        {
            println("Не может быть меньше 0")
            ch = readln()!!.toInt()
        }
        println("Введите кол-во троек")
        tr = readln()!!.toInt()
        while(tr < 0)
        {
            println("Не может быть меньше 0")
            tr = readln()!!.toInt()
        }
        println("Введите кол-во двоек")
        dv = readln()!!.toInt()
        while(dv < 0)
        {
            println("Не может быть меньше 0")
            dv = readln()!!.toInt()
        }
        count = p + ch + tr + dv
        if (count < 1)
        {
            println("Кол-во учеников не может быть 0")
            return
        }
        else println("В классе учится $count учеников")
    }catch (e:NumberFormatException){
        println("Ошибка, неверный формат числа")
    }
}