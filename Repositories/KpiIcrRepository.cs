using kpi_icr_project.Interfaces;
using kpi_icr_project.Models;
using System.Text.RegularExpressions;

namespace kpi_icr_project.Repositories
{
    public class KpiIcrRepository : IKpiIcrRepository
    {
        private readonly AppDbContext _context;

        public KpiIcrRepository(AppDbContext context)
        {
            _context = context;
        }

    }
}
