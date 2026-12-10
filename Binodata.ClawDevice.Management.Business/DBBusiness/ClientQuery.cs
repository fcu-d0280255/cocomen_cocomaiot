using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.DBBusiness
{
    public class ClientQuery
    {
        private IGenericRepository<Clients> repo;
        public ClientQuery(IGenericRepository<Clients> repo)
        {
            this.repo = repo;
        }

        public Clients SelectById(long clientId)
        {
            return repo.FindBy(client => client.ClientId == clientId).Single();
        }

        public Clients SelectByGUID(Guid clientGuid)
        {
            return repo.FindBy(client => client.ClientGUID == clientGuid).Single();
        }
        
        public Clients FindUserClient(UserInfo user)
        {
            return repo.FindBy(x => x.ClientId == user.ClientId).Single();
        }

        public Clients FindParentClient(Clients client)
        {
            return client.Clients2;
        }
        
        public IEnumerable<Clients> FindChildClients(Clients client, Func<Clients, bool> filter)
        {
            //Clients1 lazy load
            return client.Clients1.Where(filter).ToArray();
        }

        public IEnumerable<Clients> FindAll() {
            return repo.FindBy(x => true);
        }

        public bool IsNameUsed(string name)
        {
            return repo.FindBy(x => x.Name == name).Any();
        }

        public bool IsAliasUsed(string alias)
        {
            return repo.FindBy(x => x.ClientAliasesName == alias).Any();
        }
    }
}
