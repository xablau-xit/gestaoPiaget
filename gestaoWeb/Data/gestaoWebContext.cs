using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using gestaoWeb.Models;

namespace gestaoWeb.Data
{
    public class gestaoWebContext : DbContext
    {
        public gestaoWebContext (DbContextOptions<gestaoWebContext> options)
            : base(options)
        {
        }

        public DbSet<gestaoWeb.Models.Aluno> Aluno { get; set; } = default!;
    }
}
