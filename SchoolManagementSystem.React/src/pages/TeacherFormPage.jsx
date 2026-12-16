import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

const DEFAULT_OPTIONS = {
  genderOptions: ['Male', 'Female'],
  designationOptions: ['PRT', 'TGT', 'PGT', 'Principal'],
  employmentTypeOptions: ['Full-Time', 'Part-Time', 'Contract'],
  statusOptions: ['Active', 'Inactive', 'On Leave'],
  bloodGroupOptions: ['A+', 'A-', 'B+', 'B-', 'AB+', 'AB-', 'O+', 'O-'],
};

function toDateInput(val) {
  if (!val) return '';
  const d = new Date(val);
  if (Number.isNaN(d.getTime()) || d.getFullYear() <= 1) return '';
  return d.toISOString().slice(0, 10);
}

export default function TeacherFormPage() {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [options, setOptions] = useState(DEFAULT_OPTIONS);
  const [subjects, setSubjects] = useState([]);
  const [form, setForm] = useState({
    teacherId: 0,
    employeeId: '',
    name: '',
    email: '',
    phone: '',
    password: '',
    confirmPassword: '',
    dateOfBirth: '',
    sex: '',
    designation: '',
    specialization: '',
    qualification: '',
    employmentType: '',
    status: 'Active',
    emergencyContact: '',
    bloodGroup: '',
    image: '',
    address: '',
  });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(isEdit);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    api
      .get('/api/Teachers/options')
      .then(({ data }) => {
        if (data) setOptions({ ...DEFAULT_OPTIONS, ...data });
      })
      .catch(() => {});

    api
      .get('/api/Subjects/all')
      .then(({ data }) => {
        if (Array.isArray(data)) setSubjects(data);
      })
      .catch(() => {});

    if (isEdit) {
      setLoading(true);
      api
        .get(`/api/Teachers/${id}`)
        .then(({ data }) => {
          setForm({
            teacherId: data.teacherId || Number(id),
            employeeId: data.employeeId || '',
            name: data.name || '',
            email: data.email || '',
            phone: data.phone || '',
            password: '',
            confirmPassword: '',
            dateOfBirth: toDateInput(data.dateOfBirth),
            sex: data.sex || '',
            designation: data.designation || '',
            specialization: data.specialization || '',
            qualification: data.qualification || '',
            employmentType: data.employmentType || '',
            status: data.status || 'Active',
            emergencyContact: data.emergencyContact || '',
            bloodGroup: data.bloodGroup || '',
            image: data.image || '',
            address: data.address || '',
          });
        })
        .catch((err) => {
          showToast('error', extractErrorMessage(err, 'Failed to load teacher.'));
          navigate('/teachers');
        })
        .finally(() => setLoading(false));
    }
  }, [id, isEdit, navigate, showToast]);

  const setField = (field, value) => {
    setForm((prev) => ({ ...prev, [field]: value }));
  };

  const validate = () => {
    const next = {};
    if (!form.name.trim()) next.name = 'Please enter Name';
    if (!form.email.trim()) next.email = 'Please enter Email Address';
    if (!form.phone.trim()) next.phone = 'Please enter Phone Number';
    if (!isEdit && !form.password) next.password = 'Please enter Password';
    if (!isEdit && !form.confirmPassword) next.confirmPassword = 'Please enter Confirm Password';
    if (form.password && form.password !== form.confirmPassword) {
      next.confirmPassword = 'Password and Confirmation Password must match.';
    }
    if (!form.dateOfBirth) next.dateOfBirth = 'Please enter Date of Birth';
    if (!form.sex) next.sex = 'Please select Gender';
    if (!form.employmentType) next.employmentType = 'Please select Employment Type';
    if (!form.status) next.status = 'Please select Status';
    if (!form.address.trim()) next.address = 'Please enter Address';
    setErrors(next);
    return Object.keys(next).length === 0;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validate()) return;

    const payload = {
      ...form,
      teacherId: isEdit ? Number(id) : 0,
      password: form.password || '',
      confirmPassword: form.confirmPassword || '',
    };

    try {
      setSubmitting(true);
      if (isEdit) {
        await api.put(`/api/Teachers/${id}`, payload);
        showToast('success', 'Teacher updated successfully.');
      } else {
        await api.post('/api/Teachers', payload);
        showToast('success', 'Teacher created successfully.');
      }
      navigate('/teachers');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save teacher.'));
    } finally {
      setSubmitting(false);
    }
  };

  const specializationExists = subjects.some(
    (s) => s.name && s.name.toLowerCase() === (form.specialization || '').toLowerCase()
  );

  return (
    <div className="content-wrapper pt-4 px-4">
      <section className="content">
        <div className="container-fluid">
          <div className="row g-4">
            <div className="col-sm-12 col-xl-10">
              <div className="card card-primary rounded h-100 p-4">
                {loading ? (
                  <div className="py-4 text-center text-muted">Loading teacher...</div>
                ) : (
                  <form onSubmit={handleSubmit} noValidate>
                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Employee ID</label>
                          <input
                            className="form-control"
                            placeholder="e.g. EMP001"
                            value={form.employeeId}
                            onChange={(e) => setField('employeeId', e.target.value)}
                          />
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Name</label>
                          <input
                            className="form-control"
                            value={form.name}
                            onChange={(e) => setField('name', e.target.value)}
                          />
                          {errors.name && <span className="text-danger small">{errors.name}</span>}
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Email Address</label>
                          <input
                            type="email"
                            className="form-control"
                            value={form.email}
                            onChange={(e) => setField('email', e.target.value)}
                          />
                          {errors.email && <span className="text-danger small">{errors.email}</span>}
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Phone</label>
                          <input
                            className="form-control"
                            value={form.phone}
                            onChange={(e) => setField('phone', e.target.value)}
                          />
                          {errors.phone && <span className="text-danger small">{errors.phone}</span>}
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Password{' '}
                            {!isEdit ? (
                              <span className="text-danger">*</span>
                            ) : (
                              <small className="text-muted">(leave blank to keep current)</small>
                            )}
                          </label>
                          <input
                            type="password"
                            className="form-control"
                            value={form.password}
                            onChange={(e) => setField('password', e.target.value)}
                          />
                          {errors.password && <span className="text-danger small">{errors.password}</span>}
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Confirm Password {!isEdit && <span className="text-danger">*</span>}
                          </label>
                          <input
                            type="password"
                            className="form-control"
                            value={form.confirmPassword}
                            onChange={(e) => setField('confirmPassword', e.target.value)}
                          />
                          {errors.confirmPassword && (
                            <span className="text-danger small">{errors.confirmPassword}</span>
                          )}
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Date of Birth</label>
                          <input
                            type="date"
                            className="form-control"
                            value={form.dateOfBirth}
                            onChange={(e) => setField('dateOfBirth', e.target.value)}
                          />
                          {errors.dateOfBirth && <span className="text-danger small">{errors.dateOfBirth}</span>}
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Gender</label>
                          <select
                            className="form-control"
                            value={form.sex}
                            onChange={(e) => setField('sex', e.target.value)}
                          >
                            <option value="">-- Select Gender --</option>
                            {options.genderOptions.map((g) => (
                              <option key={g} value={g}>
                                {g}
                              </option>
                            ))}
                          </select>
                          {errors.sex && <span className="text-danger small">{errors.sex}</span>}
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Designation</label>
                          <select
                            className="form-control"
                            value={form.designation}
                            onChange={(e) => setField('designation', e.target.value)}
                          >
                            <option value="">-- Select Designation --</option>
                            {options.designationOptions.map((d) => (
                              <option key={d} value={d}>
                                {d}
                              </option>
                            ))}
                          </select>
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Specialization</label>
                          <select
                            className="form-control"
                            value={form.specialization}
                            onChange={(e) => setField('specialization', e.target.value)}
                          >
                            <option value="">-- Select Specialization --</option>
                            {subjects
                              .filter((s) => s.name)
                              .map((s) => (
                                <option key={s.subjectId} value={s.name}>
                                  {s.subjectCode ? `${s.name} (${s.subjectCode})` : s.name}
                                </option>
                              ))}
                            {form.specialization && !specializationExists && (
                              <option value={form.specialization}>{form.specialization}</option>
                            )}
                          </select>
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Qualification</label>
                          <input
                            className="form-control"
                            placeholder="e.g. M.Sc, B.Ed"
                            value={form.qualification}
                            onChange={(e) => setField('qualification', e.target.value)}
                          />
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Employment Type <span className="text-danger">*</span>
                          </label>
                          <select
                            className="form-control"
                            value={form.employmentType}
                            onChange={(e) => setField('employmentType', e.target.value)}
                          >
                            <option value="">-- Select Employment Type --</option>
                            {options.employmentTypeOptions.map((emp) => (
                              <option key={emp} value={emp}>
                                {emp}
                              </option>
                            ))}
                          </select>
                          {errors.employmentType && (
                            <span className="text-danger small">{errors.employmentType}</span>
                          )}
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Status</label>
                          <select
                            className="form-control"
                            value={form.status}
                            onChange={(e) => setField('status', e.target.value)}
                          >
                            <option value="">-- Select Status --</option>
                            {options.statusOptions.map((st) => (
                              <option key={st} value={st}>
                                {st}
                              </option>
                            ))}
                          </select>
                          {errors.status && <span className="text-danger small">{errors.status}</span>}
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Emergency Contact</label>
                          <input
                            className="form-control"
                            value={form.emergencyContact}
                            onChange={(e) => setField('emergencyContact', e.target.value)}
                          />
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Blood Group</label>
                          <select
                            className="form-control"
                            value={form.bloodGroup}
                            onChange={(e) => setField('bloodGroup', e.target.value)}
                          >
                            <option value="">-- Select Blood Group --</option>
                            {options.bloodGroupOptions.map((bg) => (
                              <option key={bg} value={bg}>
                                {bg}
                              </option>
                            ))}
                          </select>
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Image</label>
                          <input
                            type="file"
                            className="form-control"
                            accept="image/*"
                            style={{ height: 'auto' }}
                            onChange={(e) => {
                              const file = e.target.files?.[0];
                              if (file) setField('image', file.name);
                            }}
                          />
                          {isEdit && form.image && (
                            <small className="text-muted d-block mt-1">Current image: {form.image}</small>
                          )}
                        </div>
                      </div>
                    </div>

                    <div className="form-group">
                      <label className="control-label">Address</label>
                      <textarea
                        className="form-control"
                        rows={2}
                        value={form.address}
                        onChange={(e) => setField('address', e.target.value)}
                      />
                      {errors.address && <span className="text-danger small">{errors.address}</span>}
                    </div>

                    <div className="form-group mt-3">
                      <button type="submit" className="btn btn-primary" disabled={submitting}>
                        {submitting ? 'Saving...' : 'Save'}
                      </button>
                      <button
                        type="button"
                        onClick={() => navigate('/teachers')}
                        className="btn btn-primary mb-2"
                        style={{ float: 'right' }}
                      >
                        Back
                      </button>
                    </div>
                  </form>
                )}
              </div>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
