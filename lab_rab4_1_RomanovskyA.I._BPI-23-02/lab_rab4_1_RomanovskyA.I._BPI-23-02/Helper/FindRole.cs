using lab_rab4_1_RomanovskyA.I._BPI_23_02.Model;

namespace lab_rab4_1_RomanovskyA.I._BPI_23_02.Helper
{
    public class FindRole
    {
        int id;
        public FindRole(int id)
        {
            this.id = id;
        }
        public bool RolePredicate(Role role)
        {
            return role.Id == id;
        }
    }
}
