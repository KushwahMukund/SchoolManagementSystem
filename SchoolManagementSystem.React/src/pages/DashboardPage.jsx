import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  BarElement,
  Title,
  Tooltip,
  Legend,
} from 'chart.js';
import { Bar } from 'react-chartjs-2';
import api, { extractErrorMessage } from '../services/api';
import { useToast } from '../context/ToastContext';

ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend);

const EXAM_TYPES = [
  { value: 3, label: 'Quarterly', title: 'Quarterly Examination' },
  { value: 1, label: 'Final', title: 'Final Examination' },
  { value: 2, label: 'Half Yearly', title: 'Half Yearly Examination' },
  { value: 4, label: 'Monthly', title: 'Monthly Examination' },
  { value: 5, label: 'Weekly', title: 'Weekly Examination' },
  { value: 0, label: 'All Exams', title: 'All Examinations' },
];

export default function DashboardPage() {
  const { showToast } = useToast();
  const [selectedExamType, setSelectedExamType] = useState(3);
  const [dashboard, setDashboard] = useState(null);
  const [results, setResults] = useState([]);
  const [showDetails, setShowDetails] = useState(false);
  const [loading, setLoading] = useState(true);

  const [marksheetModal, setMarksheetModal] = useState({
    open: false,
    loading: false,
    items: [],
  });

  const loadDashboard = useCallback(
    async (examType) => {
      try {
        setLoading(true);
        const { data } = await api.get('/api/Dashboard', {
          params: { examType },
        });
        setSelectedExamType(data?.selectedExamType ?? examType);
        setDashboard(data?.dashboard || null);
        setResults(Array.isArray(data?.results) ? data.results : []);
      } catch (err) {
        showToast('error', extractErrorMessage(err, 'Failed to load dashboard data.'));
      } finally {
        setLoading(false);
      }
    },
    [showToast]
  );

  useEffect(() => {
    loadDashboard(selectedExamType);
  }, [loadDashboard, selectedExamType]);

  const openTopperMarksheet = async (studentId, examType) => {
    setMarksheetModal({ open: true, loading: true, items: [] });
    try {
      const { data } = await api.get(`/api/Dashboard/topper-marksheet/${studentId}`, {
        params: { examType },
      });
      setMarksheetModal({
        open: true,
        loading: false,
        items: Array.isArray(data) ? data : [],
      });
    } catch (err) {
      setMarksheetModal({ open: false, loading: false, items: [] });
      showToast('error', extractErrorMessage(err, 'Unable to load marksheet details.'));
    }
  };

  const summary = dashboard?.summary || {
    totalStudents: 0,
    newAdmissions: 0,
    presentTeachers: 0,
    absentTeachers: 0,
  };
  const attendance = dashboard?.attendance || {
    attendancePercentage: 0,
    hasTodayAttendance: false,
    presentCount: 0,
    absentCount: 0,
    onLeaveCount: 0,
  };
  const classResults = dashboard?.classResults || [];
  const recentActivities = dashboard?.recentActivities || [];
  const upcomingEvents = dashboard?.upcomingEvents || [];
  const academicYearLabel = dashboard?.academicYearLabel || `${new Date().getFullYear()}`;

  const selectedExamTitle =
    EXAM_TYPES.find((t) => t.value === selectedExamType)?.title || 'Quarterly Examination';

  const absentFormatted =
    summary.absentTeachers >= 0 && summary.absentTeachers < 10
      ? String(summary.absentTeachers).padStart(2, '0')
      : String(summary.absentTeachers);

  const chartData = {
    labels: classResults.map((c) => c.className),
    datasets: [
      {
        label: 'Average Percentage',
        data: classResults.map((c) => c.averagePercentage),
        backgroundColor: '#5499F8',
        hoverBackgroundColor: '#3b82f6',
        borderWidth: 0,
        borderRadius: { topLeft: 8, topRight: 8, bottomLeft: 0, bottomRight: 0 },
        borderSkipped: 'bottom',
        barPercentage: 0.72,
        categoryPercentage: 0.82,
      },
    ],
  };

  const chartOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { display: false },
      tooltip: {
        mode: 'index',
        intersect: false,
        backgroundColor: '#ffffff',
        titleColor: '#111827',
        bodyColor: '#374151',
        borderColor: '#e5e7eb',
        borderWidth: 1,
        padding: 12,
        callbacks: {
          label: (ctx) => ` Average Percentage  ${ctx.parsed.y}%`,
        },
      },
    },
    scales: {
      x: {
        grid: { display: false },
        border: { display: false },
        ticks: { color: '#374151', font: { size: 13 }, padding: 8 },
      },
      y: {
        min: 0,
        max: 100,
        border: { display: false, dash: [3, 3] },
        grid: { color: '#eef2f7' },
        ticks: {
          stepSize: 25,
          color: '#6b7280',
          font: { size: 12 },
          padding: 10,
          callback: (value) => `${value}%`,
        },
      },
    },
  };

  const marksheetFirst = marksheetModal.items[0];
  const marksheetTotal = marksheetModal.items.reduce((acc, item) => acc + (item.marks || 0), 0);
  const marksheetPercentage =
    marksheetModal.items.length > 0
      ? (marksheetTotal / marksheetModal.items.length).toFixed(2).replace(/\.00$/, '')
      : '0';

  return (
    <div className="content-wrapper sms-dashboard pt-4 px-3 px-md-4 pb-4">
      <div className="content-header px-0 pt-0 pb-3">
        <div className="container-fluid">
          <div className="d-flex flex-wrap justify-content-between align-items-center">
            <h1 className="m-0 font-weight-bold text-dark" style={{ fontSize: '1.65rem' }}>
              Dashboard
            </h1>
          </div>
        </div>
      </div>

      <section className="content px-0">
        <div className="container-fluid">
          {/* Row 1 - Summary Cards */}
          <div className="row">
            <div className="col-xl-3 col-md-6 col-12 mb-3">
              <Link to="/students" className="sms-summary-card sms-summary-card--students">
                <div>
                  <div className="sms-summary-value">{loading ? '...' : summary.totalStudents}</div>
                  <div className="sms-summary-label">Total Students</div>
                </div>
                <div className="sms-summary-icon">
                  <i className="fas fa-user-friends" />
                </div>
              </Link>
            </div>
            <div className="col-xl-3 col-md-6 col-12 mb-3">
              <Link to="/students" className="sms-summary-card sms-summary-card--admissions">
                <div>
                  <div className="sms-summary-value">{loading ? '...' : summary.newAdmissions}</div>
                  <div className="sms-summary-label">New Admissions</div>
                </div>
                <div className="sms-summary-icon">
                  <i className="fas fa-user-plus" />
                </div>
              </Link>
            </div>
            <div className="col-xl-3 col-md-6 col-12 mb-3">
              <Link to="/teacher-attendance" className="sms-summary-card sms-summary-card--present">
                <div>
                  <div className="sms-summary-value">{loading ? '...' : summary.presentTeachers}</div>
                  <div className="sms-summary-label">Present Teachers</div>
                </div>
                <div className="sms-summary-icon">
                  <i className="fas fa-user-check" />
                </div>
              </Link>
            </div>
            <div className="col-xl-3 col-md-6 col-12 mb-3">
              <Link to="/teacher-attendance" className="sms-summary-card sms-summary-card--absent">
                <div>
                  <div className="sms-summary-value">{loading ? '...' : absentFormatted}</div>
                  <div className="sms-summary-label">Absent Teachers</div>
                </div>
                <div className="sms-summary-icon">
                  <i className="fas fa-user-times" />
                </div>
              </Link>
            </div>
          </div>

          {/* Row 2 - Attendance Overview */}
          <div className="row mb-4">
            <div className="col-12">
              <div className="sms-panel-card p-4">
                <div className="d-flex flex-wrap justify-content-between align-items-center mb-2">
                  <h2 className="sms-panel-title">Today&apos;s Student Attendance</h2>
                  {!attendance.hasTodayAttendance && (
                    <Link to="/attendance" className="text-primary small font-weight-semibold">
                      No attendance marked today &middot; Mark Attendance &rarr;
                    </Link>
                  )}
                </div>

                <div className="sms-attendance-percent mb-2">{attendance.attendancePercentage}%</div>

                <div
                  className="sms-attendance-track mb-4"
                  role="progressbar"
                  aria-valuenow={attendance.attendancePercentage}
                  aria-valuemin={0}
                  aria-valuemax={100}
                >
                  <div
                    className="sms-attendance-fill"
                    style={{ width: `${attendance.attendancePercentage}%` }}
                  />
                </div>

                <div className="row">
                  <div className="col-4">
                    <div className="sms-attendance-stat-value">
                      {Number(attendance.presentCount || 0).toLocaleString()}
                    </div>
                    <div className="sms-attendance-stat-label">Present</div>
                  </div>
                  <div className="col-4">
                    <div className="sms-attendance-stat-value">
                      {Number(attendance.absentCount || 0).toLocaleString()}
                    </div>
                    <div className="sms-attendance-stat-label">Absent</div>
                  </div>
                  <div className="col-4">
                    <div className="sms-attendance-stat-value">
                      {Number(attendance.onLeaveCount || 0).toLocaleString()}
                    </div>
                    <div className="sms-attendance-stat-label">On Leave</div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          {/* Row 3 - Academic Performance */}
          <div className="row mb-4">
            <div className="col-12">
              <div className="sms-panel-card p-4">
                <div className="d-flex flex-wrap justify-content-between align-items-start mb-3">
                  <div>
                    <h2 className="sms-panel-title">Overall Student Results</h2>
                    <div className="sms-panel-subtitle mt-1">{selectedExamTitle}</div>
                  </div>
                  <div className="d-flex flex-wrap align-items-center mt-2 mt-sm-0">
                    <div className="mr-2">
                      <select
                        id="dashboardExamTypeFilter"
                        className="form-control form-control-sm"
                        aria-label="Filter results by exam type"
                        value={selectedExamType}
                        onChange={(e) => setSelectedExamType(Number(e.target.value))}
                      >
                        {EXAM_TYPES.map((opt) => (
                          <option key={opt.value} value={opt.value}>
                            {opt.label}
                          </option>
                        ))}
                      </select>
                    </div>
                    <span className="sms-year-pill mr-2">{academicYearLabel}</span>
                    {results.length > 0 && (
                      <button
                        type="button"
                        className="btn btn-sm btn-outline-secondary"
                        onClick={() => setShowDetails((prev) => !prev)}
                      >
                        <i className="fas fa-list mr-1" /> Details ({results.length})
                      </button>
                    )}
                  </div>
                </div>

                {classResults.length > 0 ? (
                  <div style={{ position: 'relative', height: '300px' }}>
                    <Bar data={chartData} options={chartOptions} />
                  </div>
                ) : (
                  <div className="text-center text-muted py-5">
                    <i className="fas fa-chart-bar fa-2x mb-2 text-secondary" />
                    <div>No student results recorded for {selectedExamTitle}.</div>
                  </div>
                )}

                {results.length > 0 && showDetails && (
                  <div className="mt-4">
                    <div className="table-responsive" style={{ maxHeight: '360px', overflowY: 'auto' }}>
                      <table className="table text-start align-middle table-bordered table-hover mb-0">
                        <thead className="thead-light">
                          <tr>
                            <th>Position</th>
                            <th>Year</th>
                            <th>Standard</th>
                            <th>Student</th>
                            <th>Exam Type</th>
                            <th>Total Marks</th>
                            <th>Percentage</th>
                            <th>Action</th>
                          </tr>
                        </thead>
                        <tbody>
                          {results.map((item, idx) => (
                            <tr key={`${item.studentId}-${item.type}-${idx}`}>
                              <td>
                                {item.position === 1 ? (
                                  <span className="badge badge-warning">{item.positionLabel}</span>
                                ) : item.position === 2 || item.position === 3 ? (
                                  <span className="badge badge-secondary">{item.positionLabel}</span>
                                ) : (
                                  <span>{item.positionLabel}</span>
                                )}
                              </td>
                              <td>{item.year > 0 ? item.year : '-'}</td>
                              <td>{item.standardLabel}</td>
                              <td>{item.studentName}</td>
                              <td>{item.examTypeDescription}</td>
                              <td>{item.totalMarks}</td>
                              <td>{Number(item.percentage || 0).toFixed(2).replace(/\.00$/, '')}%</td>
                              <td>
                                <button
                                  type="button"
                                  className="btn btn-sm btn-primary"
                                  onClick={() => openTopperMarksheet(item.studentId, item.type)}
                                >
                                  Detail
                                </button>
                              </td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  </div>
                )}
              </div>
            </div>
          </div>

          {/* Row 4 - Recent Activities and Upcoming Events */}
          <div className="row">
            <div className="col-lg-6 col-12 mb-3">
              <div className="sms-panel-card p-4 h-100">
                <h2 className="sms-panel-title mb-2">Recent Activities</h2>
                {recentActivities.length > 0 ? (
                  recentActivities.map((activity, idx) => (
                    <div className="sms-feed-item" key={idx}>
                      <div className={`sms-feed-icon ${activity.iconColorClass || 'text-primary'}`}>
                        <i className={activity.iconClass || 'fas fa-circle'} />
                      </div>
                      <div>
                        <div className="sms-feed-title">{activity.title}</div>
                        <div className="sms-feed-subtitle">{activity.subtitle}</div>
                      </div>
                    </div>
                  ))
                ) : (
                  <div className="text-muted py-4 text-center">No recent activities found.</div>
                )}
              </div>
            </div>

            <div className="col-lg-6 col-12 mb-3">
              <div className="sms-panel-card p-4 h-100">
                <h2 className="sms-panel-title mb-2">Upcoming Events</h2>
                {upcomingEvents.length > 0 ? (
                  upcomingEvents.map((ev, idx) => (
                    <div className="sms-feed-item" key={idx}>
                      <div className={`sms-feed-icon ${ev.iconColorClass || 'text-info'}`}>
                        <i className={ev.iconClass || 'fas fa-calendar'} />
                      </div>
                      <div>
                        <div className="sms-feed-title">{ev.title}</div>
                        <div className="sms-feed-subtitle">{ev.dateLabel}</div>
                      </div>
                    </div>
                  ))
                ) : (
                  <div className="text-muted py-4 text-center">No upcoming exams or events scheduled.</div>
                )}
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* Topper Marksheet Modal matching _TopperMarksheet.cshtml */}
      {marksheetModal.open && (
        <div
          className="sms-modal-backdrop"
          onClick={() => setMarksheetModal({ open: false, loading: false, items: [] })}
        >
          <div className="modal fade show" tabIndex={-1} role="dialog">
            <div className="modal-dialog modal-lg" onClick={(e) => e.stopPropagation()}>
              <div className="modal-content">
                <div className="modal-header">
                  <h5 className="modal-title">
                    Result {marksheetFirst ? `- ${marksheetFirst.examTypeDescription} Exam` : ''}
                  </h5>
                  <button
                    type="button"
                    className="close"
                    aria-label="Close"
                    onClick={() => setMarksheetModal({ open: false, loading: false, items: [] })}
                  >
                    <span aria-hidden="true">&times;</span>
                  </button>
                </div>
                <div className="modal-body p-0">
                  {marksheetModal.loading ? (
                    <div className="p-4 text-center text-muted">Loading marksheet...</div>
                  ) : (
                    <div className="table-responsive">
                      <table className="table text-start align-middle table-bordered table-hover mb-0">
                        <thead>
                          <tr>
                            <th>Name</th>
                            <td colSpan={2}>{marksheetFirst?.studentName || '-'}</td>
                          </tr>
                          <tr>
                            <th>Standard</th>
                            <td colSpan={2}>{marksheetFirst?.standardLabel || '-'}</td>
                          </tr>
                          <tr>
                            <th>Exam Type</th>
                            <td colSpan={2}>{marksheetFirst?.examTypeDescription || '-'}</td>
                          </tr>
                          <tr>
                            <th>Exam Name</th>
                            <th>Subject</th>
                            <th>Marks</th>
                          </tr>
                        </thead>
                        <tbody>
                          {marksheetModal.items.length > 0 ? (
                            <>
                              {marksheetModal.items.map((item, idx) => (
                                <tr key={idx}>
                                  <td>{item.examName || item.examTypeDescription}</td>
                                  <td>{item.subjectName}</td>
                                  <td>{item.marks}</td>
                                </tr>
                              ))}
                              <tr>
                                <th colSpan={2}>Total Marks</th>
                                <td>
                                  <strong>{marksheetTotal}</strong>
                                </td>
                              </tr>
                              <tr>
                                <th colSpan={2}>Percentage</th>
                                <td>
                                  <strong>{marksheetPercentage}%</strong>
                                </td>
                              </tr>
                            </>
                          ) : (
                            <tr>
                              <td colSpan={3} className="text-center text-muted">
                                No subject marks found.
                              </td>
                            </tr>
                          )}
                        </tbody>
                      </table>
                    </div>
                  )}
                </div>
                <div className="modal-footer">
                  <button
                    type="button"
                    className="btn btn-secondary"
                    onClick={() => setMarksheetModal({ open: false, loading: false, items: [] })}
                  >
                    Close
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
