using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using DataAccessLayer.Repository;
using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntityFramework
{
    public class EFReservationDal : GenericRepository<Reservation>, IReservationDal
    {
        public List<Reservation> GetListWithReservationByAccepted(int id)
        {
            using (var context = new Context())
            {
                return context.Reservations.Include(x => x.Destination).Where(x => x.Status == "Onaylandı" && x.AppUserID == id).ToList();
            }
        }

        public List<Reservation> GetListWithReservationByPrevious(int id)
        {
            using (var context = new Context())
            {
                return context.Reservations.Include(x => x.Destination).Where(x => x.Status == "Geçmiş Rezervasyon" && x.AppUserID == id).ToList();
            }
        }

        public List<Reservation> GetListWithReservationByWaitApproval(int id)
        {
            using (var context = new Context())
            {
                return context.Reservations.Include(x => x.Destination).Where(x => x.Status == "Onay Bekliyor" && x.AppUserID == id).ToList();
            }
        }

        public void ApprovalReservations(int id)
        {
            using (var context = new Context())
            {
                var value = context.Reservations.Find(id);
                value.Status = "Onaylandı";
                context.Reservations.Update(value);
                context.SaveChanges();
            }
        }

        public List<Reservation> GetListReservations()
        {
            using (var context = new Context())
            {
                
                return context.Reservations.Include(x => x.Destination).Include(x => x.AppUser).Where(y => y.Status == "Onay Bekliyor" || y.Status == "Onaylandı").ToList();
            }
        }

    }
}
