import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

const DEFAULT_OPTIONS = {
  classSuggestions: [
    'Class 1', 'Class 2', 'Class 3', 'Class 4', 'Class 5', 'Class 6',
    'Class 7', 'Class 8', 'Class 9', 'Class 10', 'Class 11', 'Class 12',
  ],
  sectionSuggestions: ['A', 'B', 'C', 'D'],
  statusOptions: ['Active', 'Inactive', 'Transferred'],
  bloodGroupOptions: ['A+', 'A-', 'B+', 'B-', 'AB+', 'AB-', 'O+', 'O-'],
};

function toDateInput(val) {
  if (!val) return '';
  const d = new Date(val);
  if (Number.isNaN(d.getTime()) || d.getFullYear() <= 1) return '';
  return d.toISOString().slice(0, 10);
}

export default function StudentFormPage() {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [options, setOptions] = useState(DEFAULT_OPTIONS);
  const [form, setForm] = useState({
    studentId: 0,
    admissionNumber: '',
    admissionDate: new Date().toISOString().slice(0, 10),
    class: '',
    section: '',
    rollNumber: '',
    academicYear: '2026-27',
    name: '',
    parentName: '',
    email: '',
    phone: '',
    password: '',
    confirmPassword: '',
    dateOfBirth: '',
    sex: '',
    fatherPhone: '',
    motherPhone: '',
    guardianName: '',
    guardianRelationship: '',
    emergencyContact: '',
    bloodGroup: '',
    previousSchool: '',
    studentStatus: 'Active',
    image: '',
    address: '',
  });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(isEdit);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    api
      .get('/api/Students/options')
      .then(({ data }) => {
        if (data) setOptions({ ...DEFAULT_OPTIONS, ...data });
      })
      .catch(() => {});

    if (isEdit) {
      setLoading(true);
      api
        .get(`/api/Students/${id}`)
        .then(({ data }) => {
          setForm({
            studentId: data.studentId || Number(id),
            admissionNumber: data.admissionNumber || '',
            admissionDate: toDateInput(data.admissionDate),
            class: data.class || '',
            section: data.section || '',
            rollNumber: data.rollNumber || '',
            academicYear: data.academicYear || '2026-27',
            name: data.name || '',
            parentName: data.parentName || '',
            email: data.email || '',
            phone: data.phone || '',
            password: '',
            confirmPassword: '',
            dateOfBirth: toDateInput(data.dateOfBirth),
            sex: data.sex || '',
            fatherPhone: data.fatherPhone || '',
            motherPhone: data.motherPhone || '',
            guardianName: data.guardianName || '',
            guardianRelationship: data.guardianRelationship || '',
            emergencyContact: data.emergencyContact || '',
            bloodGroup: data.bloodGroup || '',
            previousSchool: data.previousSchool || '',
            studentStatus: data.studentStatus || 'Active',
            image: data.image || '',
            address: data.address || '',
          });
        })
        .catch((err) => {
          showToast('error', extractErrorMessage(err, 'Failed to load student.'));
          navigate('/students');
        })
        .finally(() => setLoading(false));
    }
  }, [id, isEdit, navigate, showToast]);

  const setField = (field, value) => {
    setForm((prev) => ({ ...prev, [field]: value }));
  };

  const validate = () => {
    const next = {};
    if (!form.admissionNumber.trim()) next.admissionNumber = 'Please enter Admission Number';
    if (!form.admissionDate) next.admissionDate = 'Please enter Admission Date';
    if (!form.class.trim()) next.class = 'Please enter Class';
    if (!form.section.trim()) next.section = 'Please enter Section';
    if (!form.rollNumber.trim()) next.rollNumber = 'Please enter Roll Number';
    if (!form.academicYear.trim()) next.academicYear = 'Please enter Academic Year';
    if (!form.name.trim()) next.name = 'Please enter Name';
    if (!form.parentName.trim()) next.parentName = "Please enter Parent's Name";
    if (!form.email.trim()) next.email = 'Please enter Email Address';
    if (!form.phone.trim()) next.phone = 'Please enter Phone Number';
    if (!isEdit && !form.password) next.password = 'Please enter Password';
    if (!isEdit && !form.confirmPassword) next.confirmPassword = 'Please enter Confirm Password';
    if (form.password && form.password !== form.confirmPassword) {
      next.confirmPassword = 'Password and Confirmation Password must match.';
    }
    if (!form.dateOfBirth) next.dateOfBirth = 'Please enter Date of Birth';
    if (!form.sex) next.sex = 'Please select Gender';
    if (!form.fatherPhone.trim()) next.fatherPhone = 'Please enter Father Phone';
    if (!form.emergencyContact.trim()) next.emergencyContact = 'Please enter Emergency Contact';
    if (!form.studentStatus) next.studentStatus = 'Please select Student Status';
    if (!form.address.trim()) next.address = 'Please enter Address';
    setErrors(next);
    return Object.keys(next).length === 0;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validate()) return;

    const payload = {
      ...form,
      studentId: isEdit ? Number(id) : 0,
      password: form.password || '',
      confirmPassword: form.confirmPassword || '',
    };

    try {
      setSubmitting(true);
      if (isEdit) {
        await api.put(`/api/Students/${id}`, payload);
        showToast('success', 'Student updated successfully.');
      } else {
        await api.post('/api/Students', payload);
        showToast('success', 'Student created successfully.');
      }
      navigate('/students');
    } catch (err) {
      showToast('error', extractErrorMessage(err, 'Failed to save student.'));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="content-wrapper pt-4 px-4">
      <section className="content">
        <div className="container-fluid">
          <div className="row g-4">
            <div className="col-sm-12 col-xl-10">
              <div className="card card-primary rounded h-100 p-4">
                {loading ? (
                  <div className="py-4 text-center text-muted">Loading student...</div>
                ) : (
                  <form onSubmit={handleSubmit} noValidate>
                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Admission Number <span className="text-danger">*</span>
                          </label>
                          <input
                            className="form-control"
                            placeholder="e.g. ADM-2026-001"
                            value={form.admissionNumber}
                            onChange={(e) => setField('admissionNumber', e.target.value)}
                          />
                          {errors.admissionNumber && <span className="text-danger small">{errors.admissionNumber}</span>}
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Admission Date <span className="text-danger">*</span>
                          </label>
                          <input
                            type="date"
                            className="form-control"
                            value={form.admissionDate}
                            onChange={(e) => setField('admissionDate', e.target.value)}
                          />
                          {errors.admissionDate && <span className="text-danger small">{errors.admissionDate}</span>}
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Class <span className="text-danger">*</span>
                          </label>
                          <input
                            className="form-control"
                            list="classSuggestions"
                            placeholder="e.g. Class 1, Class 10"
                            value={form.class}
                            onChange={(e) => setField('class', e.target.value)}
                          />
                          <datalist id="classSuggestions">
                            {options.classSuggestions.map((cls) => (
                              <option key={cls} value={cls} />
                            ))}
                          </datalist>
                          {errors.class && <span className="text-danger small">{errors.class}</span>}
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Section <span className="text-danger">*</span>
                          </label>
                          <input
                            className="form-control"
                            list="sectionSuggestions"
                            placeholder="e.g. A, B, C"
                            value={form.section}
                            onChange={(e) => setField('section', e.target.value)}
                          />
                          <datalist id="sectionSuggestions">
                            {options.sectionSuggestions.map((sec) => (
                              <option key={sec} value={sec} />
                            ))}
                          </datalist>
                          {errors.section && <span className="text-danger small">{errors.section}</span>}
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Roll Number <span className="text-danger">*</span>
                          </label>
                          <input
                            className="form-control"
                            placeholder="e.g. 101"
                            value={form.rollNumber}
                            onChange={(e) => setField('rollNumber', e.target.value)}
                          />
                          {errors.rollNumber && <span className="text-danger small">{errors.rollNumber}</span>}
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Academic Year <span className="text-danger">*</span>
                          </label>
                          <input
                            className="form-control"
                            placeholder="e.g. 2026-27"
                            value={form.academicYear}
                            onChange={(e) => setField('academicYear', e.target.value)}
                          />
                          {errors.academicYear && <span className="text-danger small">{errors.academicYear}</span>}
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Name <span className="text-danger">*</span>
                          </label>
                          <input
                            className="form-control"
                            value={form.name}
                            onChange={(e) => setField('name', e.target.value)}
                          />
                          {errors.name && <span className="text-danger small">{errors.name}</span>}
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Parents <span className="text-danger">*</span>
                          </label>
                          <input
                            className="form-control"
                            value={form.parentName}
                            onChange={(e) => setField('parentName', e.target.value)}
                          />
                          {errors.parentName && <span className="text-danger small">{errors.parentName}</span>}
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Email Address <span className="text-danger">*</span>
                          </label>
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
                          <label className="control-label">
                            Phone <span className="text-danger">*</span>
                          </label>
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
                          <label className="control-label">
                            Date of Birth <span className="text-danger">*</span>
                          </label>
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
                          <label className="control-label">
                            Gender <span className="text-danger">*</span>
                          </label>
                          <br />
                          <div className="form-check form-check-inline">
                            <input
                              className="form-check-input"
                              type="radio"
                              name="sex"
                              id="genderMale"
                              value="Male"
                              checked={form.sex === 'Male'}
                              onChange={(e) => setField('sex', e.target.value)}
                            />
                            <label className="form-check-label" htmlFor="genderMale">
                              Male
                            </label>
                          </div>
                          <div className="form-check form-check-inline">
                            <input
                              className="form-check-input"
                              type="radio"
                              name="sex"
                              id="genderFemale"
                              value="FeMale"
                              checked={form.sex === 'FeMale' || form.sex === 'Female'}
                              onChange={(e) => setField('sex', e.target.value)}
                            />
                            <label className="form-check-label" htmlFor="genderFemale">
                              Female
                            </label>
                          </div>
                          {errors.sex && <span className="text-danger small d-block">{errors.sex}</span>}
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Father Phone <span className="text-danger">*</span>
                          </label>
                          <input
                            className="form-control"
                            value={form.fatherPhone}
                            onChange={(e) => setField('fatherPhone', e.target.value)}
                          />
                          {errors.fatherPhone && <span className="text-danger small">{errors.fatherPhone}</span>}
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Mother Phone</label>
                          <input
                            className="form-control"
                            value={form.motherPhone}
                            onChange={(e) => setField('motherPhone', e.target.value)}
                          />
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Guardian Name</label>
                          <input
                            className="form-control"
                            placeholder="Alternative guardian"
                            value={form.guardianName}
                            onChange={(e) => setField('guardianName', e.target.value)}
                          />
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Guardian Relationship</label>
                          <input
                            className="form-control"
                            placeholder="e.g. Uncle, Aunt"
                            value={form.guardianRelationship}
                            onChange={(e) => setField('guardianRelationship', e.target.value)}
                          />
                        </div>
                      </div>
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Emergency Contact <span className="text-danger">*</span>
                          </label>
                          <input
                            className="form-control"
                            value={form.emergencyContact}
                            onChange={(e) => setField('emergencyContact', e.target.value)}
                          />
                          {errors.emergencyContact && (
                            <span className="text-danger small">{errors.emergencyContact}</span>
                          )}
                        </div>
                      </div>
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
                    </div>

                    <div className="row">
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">Previous School</label>
                          <input
                            className="form-control"
                            placeholder="Previous school details"
                            value={form.previousSchool}
                            onChange={(e) => setField('previousSchool', e.target.value)}
                          />
                        </div>
                      </div>
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Student Status <span className="text-danger">*</span>
                          </label>
                          <select
                            className="form-control"
                            value={form.studentStatus}
                            onChange={(e) => setField('studentStatus', e.target.value)}
                          >
                            <option value="">-- Select Student Status --</option>
                            {options.statusOptions.map((st) => (
                              <option key={st} value={st}>
                                {st}
                              </option>
                            ))}
                          </select>
                          {errors.studentStatus && (
                            <span className="text-danger small">{errors.studentStatus}</span>
                          )}
                        </div>
                      </div>
                    </div>

                    <div className="row">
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
                      <div className="col-md-6">
                        <div className="form-group">
                          <label className="control-label">
                            Address <span className="text-danger">*</span>
                          </label>
                          <textarea
                            className="form-control"
                            rows={2}
                            value={form.address}
                            onChange={(e) => setField('address', e.target.value)}
                          />
                          {errors.address && <span className="text-danger small">{errors.address}</span>}
                        </div>
                      </div>
                    </div>

                    <div className="form-group mt-3">
                      <button type="submit" className="btn btn-primary" disabled={submitting}>
                        {submitting ? 'Saving...' : 'Save'}
                      </button>
                      <button
                        type="button"
                        onClick={() => navigate('/students')}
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
