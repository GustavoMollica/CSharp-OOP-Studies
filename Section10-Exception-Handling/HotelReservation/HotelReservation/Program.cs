using HotelReservation.Entities;
using HotelReservation.Enums;
using HotelReservation.Exceptions;

var reservations = new List<Reservation>();
MenuOptionEnum option;
do
{
    Console.WriteLine("Digite a opcao que deseja:" +
        "\n 0 - Fazer uma reserva" +
        "\n 1 - Alterar minha reserva (so pode ser alterada para datas futuras)" +
        "\n 2 - Cancelar minha reserva" +
        "\n 3 - Encerrar");

    while (!Enum.TryParse(Console.ReadLine(), out option) || !Enum.IsDefined(option))
    {
        Console.WriteLine("Valor digitado invalido, digite uma opcao valida:");
    }

    try
    {
        int roomNumber;
        DateOnly checkIn, checkOut;
        Reservation reservation;
        if (option == MenuOptionEnum.Create)
        {
            Console.WriteLine("Digite o numero do quarto:");
            while (!int.TryParse(Console.ReadLine(), out roomNumber) || roomNumber <= 0
                || reservations.Any(x => x.RoomNumber == roomNumber))
            {
                if (reservations.Any(x => x.RoomNumber == roomNumber))
                    Console.WriteLine("Esse quarto ja possui uma reserva, digite outro numero:");
                else
                    Console.WriteLine("Valor digitado invalido, digite um numero de quarto valido:");
            }

            Console.WriteLine("Digite a data de entrada da reserva (dd/mm/aaaa):");
            while (!DateOnly.TryParse(Console.ReadLine(), out checkIn))
            {
                Console.WriteLine("Valor digitado invalido, digite uma data valida:");
            }

            Console.WriteLine("Digite a data de saida da reserva (dd/mm/aaaa):");
            while (!DateOnly.TryParse(Console.ReadLine(), out checkOut))
            {
                Console.WriteLine("Valor digitado invalido, digite uma data valida:");
            }

            reservation = new Reservation(roomNumber, checkIn, checkOut);
            reservations.Add(reservation);

            Console.WriteLine($"Reserva criada com sucesso: {reservation}");
        }
        else if (option == MenuOptionEnum.Update)
        {
            if (reservations.Count == 0)
            {
                Console.WriteLine("Nenhuma reserva cadastrada.");
            }
            else
            {
                Console.WriteLine("Digite o numero do quarto da reserva a ser alterada:");
                while (!int.TryParse(Console.ReadLine(), out roomNumber)
                    || !reservations.Any(x => x.RoomNumber == roomNumber))
                {
                    Console.WriteLine("Reserva nao encontrada, digite um numero de quarto valido:");
                }

                reservation = reservations.First(x => x.RoomNumber == roomNumber);

                Console.WriteLine($"Reserva atual: {reservation}");

                Console.WriteLine("Digite a nova data de entrada (dd/mm/aaaa):");
                while (!DateOnly.TryParse(Console.ReadLine(), out checkIn))
                {
                    Console.WriteLine("Valor digitado invalido, digite uma data valida:");
                }

                Console.WriteLine("Digite a nova data de saida (dd/mm/aaaa):");
                while (!DateOnly.TryParse(Console.ReadLine(), out checkOut))
                {
                    Console.WriteLine("Valor digitado invalido, digite uma data valida:");
                }

                reservation.UpdateDates(checkIn, checkOut);
                Console.WriteLine($"Reserva alterada com sucesso: {reservation}");
            }
        }
        else if (option == MenuOptionEnum.Cancel)
        {
            if (reservations.Count == 0)
            {
                Console.WriteLine("Nenhuma reserva cadastrada.");
            }
            else
            {
                Console.WriteLine("Digite o numero do quarto da reserva a ser cancelada:");
                while (!int.TryParse(Console.ReadLine(), out roomNumber)
                    || !reservations.Any(x => x.RoomNumber == roomNumber))
                {
                    Console.WriteLine("Reserva nao encontrada, digite um numero de quarto valido:");
                }

                reservation = reservations.First(x => x.RoomNumber == roomNumber);

                reservations.Remove(reservation);
                Console.WriteLine("Reserva cancelada com sucesso!");
            }
        }
    }
    catch (DomainException ex)
    {
        Console.WriteLine($"Erro na reserva: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro inesperado: {ex.Message}");
    }
} while (option != MenuOptionEnum.Exit);
