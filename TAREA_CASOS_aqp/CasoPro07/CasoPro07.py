
importe = int(input("Importe monetario: "))

billete100 = importe // 100
importe = importe % 100

billete50 = importe // 50
importe = importe % 50

billete20 = importe // 20
importe = importe % 20

billete10 = importe // 10
importe = importe % 10

moneda5 = importe // 5
importe = importe % 5

moneda2 = importe // 2
importe = importe % 2

moneda1 = importe // 1

print("Cantidad de billetes de 100:", billete100)
print("Cantidad de billetes de 50:", billete50)
print("Cantidad de billetes de 20:", billete20)
print("Cantidad de billetes de 10:", billete10)
print("Cantidad de monedas de 5:", moneda5)
print("Cantidad de monedas de 2:", moneda2)
print("Cantidad de monedas de 1:", moneda1)
