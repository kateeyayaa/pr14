class Automobile {


    var brand: String
    var power: Int
    var price: Double


    constructor() {
        brand = "Неизвестно"
        power = 0
        price = 0.0
    }


    constructor(brand: String, power: Int, price: Double) {
        this.brand = brand
        this.power = power
        this.price = price
    }


    fun printInfo() {
        println("Марка: $brand")
        println("Мощность: $power л.с.")
        println("Цена: $price руб.")
    }

    fun changePrice(newPrice: Double) {
        price = newPrice
    }


    fun isExpensive(): Boolean {
        return price > 3000000
    }
}

fun main() {

    println("Введите марку автомобиля:")
    val brand = readLine() ?: ""

    println("Введите мощность:")
    val power = readLine()?.toIntOrNull() ?: 0

    println("Введите цену:")
    val price = readLine()?.toDoubleOrNull() ?: 0.0

    val car = Automobile(brand, power, price)

    println("Информация об автомобиле:")
    car.printInfo()

    println("Дорогая машина: ${car.isExpensive()}")

   
}