import { useEffect, useState } from 'react';
import { LOGIN_ROLES } from '../context/AuthContext';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

export default function RoleManagementPage() {
  const { showToast } = useToast();
  const [roleType, setRoleType] = useState('');
  const [screens, setScreens] = useState([]);
  const [details, setDetails] = useState([]);
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    api
      .get('/api/roles/screens')
      .then(({ data }) => {
        if (Array.isArray(data)) setScreens(data);
      })
      .catch(() => {});
  }, []);

  const handleRoleChange = async (selectedRole) => {
    setRoleType(selectedRole);
    setDetails([]);
    if (!selectedRole) return;

    try {
      setLoading(true);
      const { data } = await api.get(`/api/roles/${selectedRole}`);
      const existing = data?.roleDetails || [];
      const merged = screens.map((scr) => {
        const match = existing.find((d) => Number(d.screenId) === Number(scr.screenId));
        return {
          screenId: scr.screenId,
          name: scr.name,
          isAdd: Boolean(match?.isAdd),
          isEdit: Boolean(match?.isEdit),
          isDelete: Boolean(match?.isDelete),
        };
      });
      setDetails(merged);
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to load role permissions.'));
    } finally {
      setLoading(false);
    }
  };

  const togglePermission = (screenId, field) => {
    setDetails((prev) =>
      prev.map((row) => (row.screenId === screenId ? { ...row, [field]: !row[field] } : row))
    );
  };

  const handleSave = async () => {
    if (!roleType) {
      showToast('warning', 'Please select a role first.');
      return;
    }

    try {
      setSaving(true);
      await api.post(`/api/roles/${roleType}`, {
        details: details.map((d) => ({
          screenId: d.screenId,
          isAdd: d.isAdd,
          isEdit: d.isEdit,
          isDelete: d.isDelete,
        })),
      });
      showToast('success', 'Role permissions saved successfully.');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save role permissions.'));
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="content-wrapper pt-4 px-4">
      <section className="content">
        <div className="container-fluid">
          <div className="row g-4">
            <div className="col-sm-12 col-xl-12">
              <div className="card card-primary rounded h-100 p-4">
                <div className="form-group col-sm-12 col-xl-6 pl-0">
                  <label className="control-label">Role Management</label>
                  <select
                    className="form-control"
                    value={roleType}
                    onChange={(e) => handleRoleChange(e.target.value)}
                  >
                    <option value="">-Select Role--</option>
                    <option value={LOGIN_ROLES.Teacher}>Teacher</option>
                    <option value={LOGIN_ROLES.Student}>Student</option>
                  </select>
                </div>

                {loading && <div className="py-3 text-muted">Loading role permissions...</div>}

                {!loading && details.length > 0 && (
                  <div className="card card-body rounded p-4 mb-3">
                    <div className="table-responsive">
                      <table className="table">
                        <thead>
                          <tr>
                            <th>Menu</th>
                            <th>Add</th>
                            <th>Edit</th>
                            <th>Delete</th>
                          </tr>
                        </thead>
                        <tbody>
                          {details.map((row) => (
                            <tr key={row.screenId}>
                              <td>{row.name}</td>
                              <td>
                                <input
                                  type="checkbox"
                                  className="form-check-input ml-3"
                                  checked={row.isAdd}
                                  onChange={() => togglePermission(row.screenId, 'isAdd')}
                                />
                              </td>
                              <td>
                                <input
                                  type="checkbox"
                                  className="form-check-input ml-3"
                                  checked={row.isEdit}
                                  onChange={() => togglePermission(row.screenId, 'isEdit')}
                                />
                              </td>
                              <td>
                                <input
                                  type="checkbox"
                                  className="form-check-input ml-3"
                                  checked={row.isDelete}
                                  onChange={() => togglePermission(row.screenId, 'isDelete')}
                                />
                              </td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  </div>
                )}

                <div>
                  <button
                    type="button"
                    className="btn btn-primary mb-2"
                    onClick={handleSave}
                    disabled={saving || !roleType}
                  >
                    {saving ? 'Saving...' : 'Save'}
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
