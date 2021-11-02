using DataAccess.Context;
using Enums;
using Models;
using Repositorys.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositorys
{
    public class AmigosRepository : Repository<Amigo>, IAmigosService
    {
        public AmigosRepository(ApplicationDBContext context) : base(context) { }
    }
}