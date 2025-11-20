using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using DataAccessLayer.Repository;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace DataAccessLayer.EntityFramework
{
    public class EFCommentDal : GenericRepository<Comment>, ICommentDal
    {
        public List<Comment> GetListCommentWithDestination()
        {
            using (var c = new Context())
            {
                return c.Comments.Include(x => x.Destination).ToList();
            }
        }

        public List<Comment> GetListCommentWithDestinationAndUser(int id)
        {
            using (var c = new Context())
            {
                return c.Comments.Where(x => x.DestinationID == id).Include(x => x.AppUser).ToList();
            }
        }

        public void ActiveTheComment(int id)
        {
            using (var context = new Context())
            {
                var comment = context.Comments.Find(id);
                comment.CommentStatus = true;
                context.Comments.Update(comment);
                context.SaveChanges();
            }
        }

        public void PasifTheComment(int id)
        {
            using (var context = new Context())
            {
                var comment = context.Comments.Find(id);
                comment.CommentStatus = false;
                context.Comments.Update(comment);
                context.SaveChanges();
            }
        }

        public List<Comment> GetListUserComments(int id)
        {
            using (var context = new Context())
            {
                return context.Comments.Where(x => x.AppUserID == id).Include(x => x.Destination).ToList();
            }
        }

        public List<Comment> GetListCommentAndUser()
        {
            using (var context = new Context())
            {
                return context.Comments.Where(x => x.CommentStatus == true).Include(x => x.AppUser).Include(x => x.Destination).ToList();
            }
        }

    }
}
