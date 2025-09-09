
numero = int(input("Ingrese un numero 3 cifras: "))

unidad = numero % 10
decena = (numero // 10) % 10
centena = (numero // 100) % 10

print("La unidad es:", unidad)
print("La decena es:", decena)
print("La centena es:", centena)

