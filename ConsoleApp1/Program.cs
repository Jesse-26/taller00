using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ejercicio: lea 3 numeros y calcule el resultado de la suma

            Console.WriteLine("introduzca un numero: ");
            int n1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("introduzca otro numero: ");
            int n2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("introduzca otro numero: ");
            int n3 = Convert.ToInt32(Console.ReadLine());

            int suma = n1 + n2 + n3;

            Console.WriteLine("el resultado al sumar los numeros es: " + suma);

            // Ejercicio: LEA DOS NUMEROS Y CALCULE EL RESULTADO DE SU SUMA, RESTA MULTIPLICACION Y DIVISION

            Console.WriteLine("introduzca un numero: ");
            int n1_2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("introduzca otro numero: ");
            int n2_2 = Convert.ToInt32(Console.ReadLine());

            int suma2 = n1_2 + n2_2;
            int resta = n1_2 - n2_2;
            int mult = n2_2 * n1_2;
            int division = n2_2 != 0 ? n1_2 / n2_2 : 0;

            Console.WriteLine("Suma: " + suma2 + ", Resta: " + resta + ", Multiplicación: " + mult + ", División: " + division);

            // Ejercicio: DADA LAS 3 NOTAS DEL APRENDIZ CALCULE LA DEFINITIVA

            Console.WriteLine("introduzca la primera nota: ");
            double nota1_3 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("introduzca la segunda nota: ");
            double nota2_3 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("introduzca la tercera nota: ");
            double nota3_3 = Convert.ToDouble(Console.ReadLine());

            double def = (nota1_3 + nota2_3 + nota3_3) / 3;

            Console.WriteLine($"nota definitiva: {def}");

            // Ejercicio: Dadas las tres notas de un aprendiz, calcule la definitiva de la asignatura si la primera nota tiene un valor del 20%, la segunda del 30%, y la última del 50%.

            Console.Write("ingrese la primera nota (20%): ");
            double nota1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("ingrese la segunda nota (30%): ");
            double nota2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("ingrese la tercera nota (50%): ");
            double nota3 = Convert.ToDouble(Console.ReadLine());

            double definitiva = (nota1 * 0.20) + (nota2 * 0.30) + (nota3 * 0.50);

            Console.WriteLine($"la nota definitiva es: {definitiva}");

            // Ejercicio: Calcular velocidad
            Console.Write("Ingrese la distancia en kilómetros: ");
            double distancia = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese el tiempo en horas: ");
            double tiempo = Convert.ToDouble(Console.ReadLine());

            if (tiempo != 0)
            {
                double velocidad = distancia / tiempo;
                Console.WriteLine($"La velocidad fue: {velocidad} km/h\n");
            }
            else
            {
                Console.WriteLine("El tiempo no puede ser cero\n");
            }

            // Ejercicio: Calcular IVA y valor total de una compra con descuento
            Console.Write("Ingrese el valor de la compra: ");
            double valorCompra1 = Convert.ToDouble(Console.ReadLine());

            double descuento1 = valorCompra1 * 0.10;
            double valorConDescuento = valorCompra1 - descuento1;
            double iva1 = valorConDescuento * 0.19;
            double totalFactura1 = valorConDescuento + iva1;

            Console.WriteLine($"Valor con descuento: {valorConDescuento}");
            Console.WriteLine($"IVA: {iva1}");
            Console.WriteLine($"Total a pagar:{totalFactura1}\n");

            // Ejercicio: Convertir horas, minutos y segundos a solo segundos
            Console.Write("Ingrese las horas: ");
            int horas1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese los minutos: ");
            int minutos = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese los segundos:");
            int segundos = Convert.ToInt32(Console.ReadLine());

            int totalSegundos = (horas1 * 3600) + (minutos * 60) + segundos;
            Console.WriteLine($"El tiempo total en segundos es: {totalSegundos}\n");

            // Ejercicio: Cálculo de interés mensual
            Console.Write("Ingrese el capital a invertir:");
            double capital = Convert.ToDouble(Console.ReadLine());

            double ganancia = capital * 0.02;
            double totalConInteres = capital + ganancia;

            Console.WriteLine($"Ganancia en unmes: {ganancia}");
            Console.WriteLine($"Total después de un mes:{totalConInteres}");

            // Ejercicio: Sueldo con comisiones
            Console.Write("Ingrese el sueldo base: ");
            double sueldoBase = Convert.ToDouble(Console.ReadLine());

            double totalVentas = 0;
            for (int i = 1; i <= 3; i++)
            {
                Console.Write($"Ingrese el valor de la venta #{i}: ");
                totalVentas += Convert.ToDouble(Console.ReadLine());
            }

            double comision = totalVentas * 0.10;
            double totalMes = sueldoBase + comision;

            Console.WriteLine($"Comisión total: {comision}");
            Console.WriteLine($"Total a recibir en el mes: {totalMes}\n");

            // Ejercicio: Descuento del 15 % en compra
            Console.Write("Ingrese el valor total de la compra: ");
            double valorCompra2 = Convert.ToDouble(Console.ReadLine());

            double descuento2 = valorCompra2 * 0.15;
            double totalPagar1 = valorCompra2 - descuento2;

            Console.WriteLine($"Descuento: {descuento2}");
            Console.WriteLine($"Total a pagar:{totalPagar1}\n");

            // Ejercicio: Calificación final de la materia Algoritmos
            double sumaParciales = 0;
            for (int i = 1; i <= 3; i++)
            {
                Console.Write($"Ingrese la calificación parcial #{i}: ");
                sumaParciales += Convert.ToDouble(Console.ReadLine());
            }

            double promedioParciales = sumaParciales / 3;

            Console.Write("Ingrese la calificación del examen final: ");
            double examenFinal = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese la calificación del trabajo final: ");
            double trabajoFinal = Convert.ToDouble(Console.ReadLine());

            double notaFinal = (promedioParciales * 0.55) + (examenFinal * 0.30) + (trabajoFinal * 0.15);
            Console.WriteLine($"La calificación final es:{notaFinal}\n");

            // Ejercicio: Porcentaje de hombres y mujeres en un grupo
            Console.Write("Ingrese la cantidad de hombres: ");
            int hombres = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese la cantidad de mujeres: ");
            int mujeres = Convert.ToInt32(Console.ReadLine());

            int totalEstudiantes = hombres + mujeres;
            if (totalEstudiantes > 0)
            {
                double porcentajeHombres = (hombres * 100.0) / totalEstudiantes;
                double porcentajeMujeres = (mujeres * 100.0) / totalEstudiantes;

                Console.WriteLine($"Porcentaje de hombres: {porcentajeHombres}%");
                Console.WriteLine($"Porcentaje de mujeres: {porcentajeMujeres}%");
            }
            else
            {
                Console.WriteLine("No hay estudiantes en el grupo.");
            }

            // Ejercicio: Calculo de salario
            Console.Write("Ingrese las horas trabajadas: ");
            double horas2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese el valor por hora: ");
            double valorHora = Convert.ToDouble(Console.ReadLine());

            double salario1 = horas2 * valorHora;
            Console.WriteLine($"El salario es: {salario1}\n");

            // Ejercicio: Factura de 4 artículos con IVA
            double subtotal1 = 0;
            for (int i = 1; i <= 4; i++)
            {
                Console.Write($"Ingrese el valor del artículo {i}: ");
                double precio = Convert.ToDouble(Console.ReadLine());

                Console.Write($"Ingrese la cantidad del artículo {i}: ");
                int cantidad1 = Convert.ToInt32(Console.ReadLine());

                subtotal1 += precio * cantidad1;
            }

            double ivaFactura = subtotal1 * 0.19;
            double totalFactura2 = subtotal1 + ivaFactura;

            Console.WriteLine($"Subtotal: {subtotal1}");
            Console.WriteLine($"IVA:{ivaFactura}");
            Console.WriteLine($"Total a pagar: {totalFactura2}\n");

            // Ejercicio: Registro de venta con cálculo de cambio
            Console.Write("Ingrese el monto de la venta: ");
            double montoVenta = Convert.ToDouble(Console.ReadLine());

            double ivaVenta = montoVenta * 0.19;
            double totalVenta = montoVenta + ivaVenta;

            Console.WriteLine($"IVA: {ivaVenta}");
            Console.WriteLine($"Total a pagar: {totalVenta}");

            Console.Write("Ingrese el dinero entregado por el cliente: ");
            double efectivo = Convert.ToDouble(Console.ReadLine());

            if (efectivo >= totalVenta)
            {
                double cambio = efectivo - totalVenta;
                Console.WriteLine($"Cambio: {cambio}\n");
            }
            else
            {
                Console.WriteLine("Dinero insuficiente");
            }

            // Ejercicio: Conductor recibe el 19 % de lo recaudado
            Console.Write("Ingrese el total recaudado en el día: ");
            double recaudado = Convert.ToDouble(Console.ReadLine());

            double gananciaConductor = recaudado * 0.19;
            Console.WriteLine($"Ganancia del conductor: {gananciaConductor}");

            // Ejercicio: Colilla de pago del empleado

            Console.Write("Ingrese el salario del empleado: ");
            double salario2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese el valor del ahorro mensual programado: ");
            double ahorro = Convert.ToDouble(Console.ReadLine());

            double deduccionSalud = salario2 * 0.125;
            double deduccionPension = salario2 * 0.16;
            double totalDeducciones = deduccionSalud + deduccionPension + ahorro;
            double totalRecibir = salario2 - totalDeducciones;

            Console.WriteLine($"Salario: {salario2}");
            Console.WriteLine($"Ahorro mensual: {ahorro}");
            Console.WriteLine($"Aporte a Salud: {deduccionSalud}");
            Console.WriteLine($"Aporte a Pensión: {deduccionPension}");
            Console.WriteLine($"Total a recibir: {totalRecibir}");

            // Ejercicio: Cuotas de matrícula
            Console.Write("Ingrese el valor total de la matrícula: ");
            double matricula = Convert.ToDouble(Console.ReadLine());

            double cuota1 = matricula * 0.40;
            double cuota2 = matricula * 0.25;
            double cuota3 = matricula * 0.20;
            double cuota4 = matricula * 0.15;

            Console.WriteLine($"Primera cuota 40%: {cuota1}");
            Console.WriteLine($"Segunda cuota 25%: {cuota2}");
            Console.WriteLine($"Tercera cuota 20%: {cuota3}");
            Console.WriteLine($"Cuarta cuota 15%: {cuota4}");

            // Ejercicio: Notas y datos de estudiante
            Console.Write("Ingrese el nombre del estudiante: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese el programa de formación: ");
            string programa = Console.ReadLine();

            Console.Write("Ingrese la ficha del estudiante: ");
            string ficha = Console.ReadLine();

            double sumaNotas = 0;
            for (int i = 1; i <= 5; i++)
            {
                Console.Write($"Ingrese la nota {i}: ");
                sumaNotas += Convert.ToDouble(Console.ReadLine());
            }

            double promedio = sumaNotas / 5;

            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Programa: {programa}");
            Console.WriteLine($"Ficha: {ficha}");
            Console.WriteLine($"Promedio final: {promedio}\n");

            // Ejercicio: Cálculo de precio neto con descuento e IVA
            Console.Write("Ingrese el precio de compra unitario: ");
            double precioUnitario = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese la cantidad comprada: ");
            int cantidad2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese el porcentaje de descuento (10 para 10%): ");
            double descuentoPorc = Convert.ToDouble(Console.ReadLine()) / 100;

            double subtotal2 = precioUnitario * cantidad2;
            double descuento3 = subtotal2 * descuentoPorc;
            double subtotalDescuento = subtotal2 - descuento3;
            double iva2 = subtotalDescuento * 0.19;
            double precioNeto = subtotalDescuento + iva2;

            Console.WriteLine($"Subtotal: {subtotal2}");
            Console.WriteLine($"Descuento: {descuento3}");
            Console.WriteLine($"IVA (19%): {iva2}");
            Console.WriteLine($"Precio neto: {precioNeto}");

            // Ejercicio: Edad del aprendiz

            Console.Write("Ingrese el nombre del aprendiz: ");
            string nom = Console.ReadLine();

            Console.Write("Ingrese la dirección: ");
            string direccion = Console.ReadLine();

            Console.Write("Ingrese el año de nacimiento: ");
            int anioNacimiento = Convert.ToInt32(Console.ReadLine());

            int anioActual = DateTime.Now.Year;
            int edad = anioActual - anioNacimiento;

            Console.WriteLine($"Nombre: {nom}");
            Console.WriteLine($"Dirección: {direccion}");
            Console.WriteLine($"Año de nacimiento: {anioNacimiento}");
            Console.WriteLine($"Edad: {edad} años");

            // Ejercicio: tiempo de llenado de baldes

            double tiempo1L = 1.5; // hora

            double tiempo3L = tiempo1L * 3;
            double tiempo5L = tiempo1L * 5;

            Console.WriteLine($"Tiempo para llenar el balde de 1L: {tiempo1L} horas");
            Console.WriteLine($"Tiempo para llenar el balde de 3L: {tiempo3L} horas");
            Console.WriteLine($"Tiempo para llenar el balde de 5L: {tiempo5L} horas");

            Console.Write("¿Desea ingresar tamaños? (s/n): ");
            string opcion = Console.ReadLine().ToLower();

            if (opcion == "s")
            {
                for (int i = 1; i <= 3; i++)
                {
                    Console.Write($"Ingrese el tamaño del balde {i} en litros: ");
                    double litros = Convert.ToDouble(Console.ReadLine());
                    double tiempoBalde = litros * tiempo1L;
                    Console.WriteLine($"El balde de {litros}L se llena en: {tiempoBalde} horas");
                }
            }

            // Ejercicio: Tiempo para subir una montaña

            Console.Write("Ingrese la altura deseada a subir (m): ");
            double alturaDeseada = Convert.ToDouble(Console.ReadLine());

            double tiempoPorMetro = 5.0 / 7.0;  // 5 horas por 7 metros
            double tiempoEstimado = alturaDeseada * tiempoPorMetro;

            Console.WriteLine($"El escalador se demora aproximadamente {tiempoEstimado} horas en subir {alturaDeseada} metros");

            // Ejercicio: Calculo de intereses sobre un préstamo

            Console.Write("Ingrese el monto del préstamo: ");
            double monto = Convert.ToDouble(Console.ReadLine());

            double tasaAnual = 0.05;
            int años = 5;

            double interesAnual = monto * tasaAnual;
            double interesTrimestre = monto * (tasaAnual / 4);
            double interesMensual = monto * (tasaAnual / 12);
            double totalInteres5Anios = interesAnual * años;
            double totalPagar2 = monto + totalInteres5Anios;

            Console.WriteLine($"Intereses pagados en un año: {interesAnual}");
            Console.WriteLine($"Intereses pagados en el tercer trimestre: {interesTrimestre}");
            Console.WriteLine($"Intereses pagados en el primer mes: {interesMensual}");
            Console.WriteLine($"Total a pagar después de 5 años (incluyendo intereses): {totalPagar2}");

        }
    }
}