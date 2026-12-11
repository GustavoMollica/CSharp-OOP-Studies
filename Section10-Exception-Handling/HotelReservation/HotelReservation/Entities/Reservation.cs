using HotelReservation.Exceptions;
namespace HotelReservation.Entities;

public class Reservation
{
    public int RoomNumber { get; private set; }
    public DateOnly CheckInDate { get; private set; }
    public DateOnly CheckOutDate { get; private set; }

    public Reservation(int roomNumber, DateOnly checkInDate, DateOnly checkOutDate) 
    {
        ValidateCheckOutAfterCheckIn(checkInDate, checkOutDate);

        RoomNumber = roomNumber;
        CheckInDate = checkInDate;
        CheckOutDate = checkOutDate;
    }

    public int Duration() => CheckOutDate.DayNumber - CheckInDate.DayNumber;

    public void UpdateDates(DateOnly checkInDate, DateOnly checkOutDate)
    {
        ValidateUpdate(checkInDate, checkOutDate);

        CheckInDate = checkInDate;
        CheckOutDate = checkOutDate;
    }

    private void ValidateCheckOutAfterCheckIn(DateOnly checkInDate, DateOnly checkOutDate)
    {
        if(checkInDate >= checkOutDate)
            throw new DomainException("A data de entrada deve ser menor que a data de saida");
    }

    private void ValidateUpdate(DateOnly checkInDate, DateOnly checkOutDate)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        if(CheckInDate <= today)
            throw new DomainException("Reserva ja iniciada nao pode ser alterada");
        else if(checkInDate <= today)
            throw new DomainException("A alteracao so pode ser feita para datas futuras");

        ValidateCheckOutAfterCheckIn(checkInDate, checkOutDate);
    }

    public override string ToString()
    {
        return $"Quarto {RoomNumber}, entrada: {CheckInDate}, saida: {CheckOutDate}, duracao da reserva: {Duration()} dias";
    }
}
